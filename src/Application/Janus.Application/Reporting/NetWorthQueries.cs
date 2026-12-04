using Common.Application.Authorization.Abstraction;
using Common.Application.Authorization.Contracts;
using Common.Application.Cqrs.Abstractions.Queries.Handler;
using Framework.Time;
using Janus.Application.Contracts.Reporting.NetWorth;
using Janus.Application.Ledgers;
using Janus.Application.Reporting.Ports;
using Janus.Domain.Models.Core.Aggregate.ExchangeRates.Repository;
using Janus.Domain.Models.Core.Aggregate.Ledgers.Repository;
using Janus.Domain.Models.Core.Aggregate.MarketQuotes.Enums;
using Janus.Domain.Models.Core.Aggregate.MarketQuotes.Repository;
using Janus.Domain.Models.Core.Services;

namespace Janus.Application.Reporting;

internal sealed class GetNetWorthReportAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<GetNetWorthReportQuery>
{
    public Task<AuthorizationResult> AuthorizeAsync(GetNetWorthReportQuery request, CancellationToken cancellationToken) =>
        LedgerMembership.RequireMemberAsync(currentUser, members, request.LedgerId, cancellationToken);
}

internal sealed class GetNetWorthReportQueryHandler(
    ILedgerRepository ledgers,
    INetWorthReadModel netWorthReadModel,
    IExchangeRateRepository exchangeRates,
    ICommodityQuoteRepository commodityQuotes,
    IInflationIndexRepository inflationIndex,
    ISystemClock clock) : IQueryHandler<GetNetWorthReportQuery, NetWorthReportDto>
{
    public async Task<NetWorthReportDto> HandleAsync(GetNetWorthReportQuery request, CancellationToken cancellationToken)
    {
        var ledger = await ledgers.GetByIdAsync(request.LedgerId, cancellationToken).ConfigureAwait(false)
            ?? throw new Common.Domain.Exceptions.Adapters.NotFoundException("Ledger", request.LedgerId);

        var asOfOn = request.AsOfOn ?? DateOnly.FromDateTime(clock.UtcNow.UtcDateTime);

        var balances = await netWorthReadModel
            .GetPostedFunctionalBalancesByAccountTypeAsync(request.LedgerId, asOfOn, cancellationToken)
            .ConfigureAwait(false);

        var totals = NetWorthLedgerTotals.FromAccountTypeBalances(balances);

        var rates = await exchangeRates.ListForLedgerAsync(request.LedgerId, cancellationToken).ConfigureAwait(false);
        var gold = await commodityQuotes
            .ListCandidatesAsync(CommodityKind.GoldGram, request.LedgerId, cancellationToken)
            .ConfigureAwait(false);
        var inflationRows = await inflationIndex.ListCandidatesAsync(request.LedgerId, cancellationToken)
            .ConfigureAwait(false);

        var bases = MultiBasisNetWorthConverter.Convert(
            totals.NetWorthFunctional,
            ledger.BaseCurrencyCode,
            asOfOn,
            request.LedgerId,
            rates,
            gold);

        var inflation = BuildInflation(request, asOfOn, totals.NetWorthFunctional, inflationRows);

        return new NetWorthReportDto(
            request.LedgerId,
            asOfOn,
            ledger.BaseCurrencyCode.Trim().ToUpperInvariant(),
            totals.TotalAssets,
            totals.TotalLiabilities,
            totals.NetWorthFunctional,
            MapBases(bases),
            inflation);
    }

    private static NetWorthBasisBreakdownDto MapBases(MultiBasisNetWorthConverter.Snapshot bases) =>
        new(
            MapLine(bases.Irr),
            MapLine(bases.Usd),
            MapLine(bases.GoldGram));

    private static NetWorthBasisLineDto MapLine(MultiBasisNetWorthConverter.BasisAmount line) =>
        new(line.Unit, line.Amount, line.UnavailableReason);

    private static NetWorthInflationDto? BuildInflation(
        GetNetWorthReportQuery request,
        DateOnly asOfOn,
        decimal nominalFunctional,
        IReadOnlyList<Domain.Models.Core.Aggregate.MarketQuotes.InflationIndexPoint> rows)
    {
        if (rows.Count == 0)
            return null;

        var indexAsOf = SelectInflationIndex(rows, asOfOn, request.LedgerId);
        if (indexAsOf is null)
            return null;

        var baseOn = request.InflationBaseOn ?? rows.Min(r => r.EffectiveOn);
        var indexBase = SelectInflationIndex(rows, baseOn, request.LedgerId);
        if (indexBase is null)
            return null;

        var real = InflationRealValueCalculator.ToReal(nominalFunctional, indexAsOf.IndexValue, indexBase.IndexValue);

        return new NetWorthInflationDto(
            baseOn,
            indexAsOf.IndexValue,
            indexBase.IndexValue,
            real);
    }

    private static Domain.Models.Core.Aggregate.MarketQuotes.InflationIndexPoint? SelectInflationIndex(
        IReadOnlyList<Domain.Models.Core.Aggregate.MarketQuotes.InflationIndexPoint> rows,
        DateOnly asOfOn,
        Guid ledgerId)
    {
        var active = rows.Where(r => !r.IsDeleted).ToList();
        var ledger = DatedQuoteSelection.SelectAsOf(
            active.Where(r => r.LedgerId == ledgerId),
            asOfOn,
            r => r.EffectiveOn,
            r => r.CreatedAt);
        if (ledger is not null)
            return ledger;

        return DatedQuoteSelection.SelectAsOf(
            active.Where(r => r.LedgerId is null),
            asOfOn,
            r => r.EffectiveOn,
            r => r.CreatedAt);
    }
}