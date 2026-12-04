using Common.Application.Authorization.Abstraction;
using Common.Application.Authorization.Contracts;
using Common.Application.Cqrs.Abstractions.Queries.Bus;
using Common.Application.Cqrs.Abstractions.Queries.Handler;
using Common.Domain.Exceptions.Adapters;
using Framework.Time;
using Janus.Application.Contracts.Reporting.AsOf;
using Janus.Application.Contracts.Reporting.AssetProfitLoss;
using Janus.Application.Contracts.Reporting.BalanceSheet;
using Janus.Application.Contracts.Reporting.NetWorth;
using Janus.Application.Contracts.Reporting.NetWorthTrend;
using Janus.Application.Contracts.Reporting.TaxDeductible;
using Janus.Application.Ledgers;
using Janus.Application.Reporting.Ports;
using Janus.Domain.Models.Core.Aggregate.Assets.Repository;
using Janus.Domain.Models.Core.Aggregate.Ledgers.Repository;
using Janus.Domain.Models.Core.Services;

namespace Janus.Application.Reporting;

internal sealed class GetBalanceSheetReportAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<GetBalanceSheetReportQuery>
{
    public Task<AuthorizationResult> AuthorizeAsync(GetBalanceSheetReportQuery request, CancellationToken cancellationToken) =>
        LedgerMembership.RequireMemberAsync(currentUser, members, request.LedgerId, cancellationToken);
}

internal sealed class GetBalanceSheetReportQueryHandler(
    ILedgerRepository ledgers,
    INetWorthReadModel readModel,
    ISystemClock clock) : IQueryHandler<GetBalanceSheetReportQuery, BalanceSheetReportDto>
{
    public async Task<BalanceSheetReportDto> HandleAsync(GetBalanceSheetReportQuery request, CancellationToken cancellationToken)
    {
        var ledger = await ledgers.GetByIdAsync(request.LedgerId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("Ledger", request.LedgerId);

        var asOfOn = request.AsOfOn ?? DateOnly.FromDateTime(clock.UtcNow.UtcDateTime);
        var rows = await readModel.GetPostedFunctionalBalancesByAccountAsync(request.LedgerId, asOfOn, cancellationToken)
            .ConfigureAwait(false);

        var lines = rows.Select(r => new BalanceSheetAccountLine(
            r.AccountId, r.Name, r.Type, r.FunctionalBalance)).ToList();
        var sheet = PersonalBalanceSheetComposer.Compose(lines, asOfOn, ledger.BaseCurrencyCode);

        return new BalanceSheetReportDto(
            request.LedgerId,
            sheet.AsOfOn,
            sheet.FunctionalCurrencyCode,
            Map(sheet.Assets),
            Map(sheet.Liabilities),
            sheet.TotalAssets,
            sheet.TotalLiabilities,
            sheet.NetWorthFunctional);

        static IReadOnlyList<BalanceSheetAccountLineDto> Map(IReadOnlyList<BalanceSheetAccountLine> section) =>
            section.Select(l => new BalanceSheetAccountLineDto(l.AccountId, l.Name, l.Type.ToString(), l.FunctionalBalance))
                .ToArray();
    }
}

internal sealed class GetAssetProfitLossReportAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<GetAssetProfitLossReportQuery>
{
    public Task<AuthorizationResult> AuthorizeAsync(GetAssetProfitLossReportQuery request, CancellationToken cancellationToken) =>
        LedgerMembership.RequireMemberAsync(currentUser, members, request.LedgerId, cancellationToken);
}

internal sealed class GetAssetProfitLossReportQueryHandler(
    IAssetRepository assets,
    ISystemClock clock) : IQueryHandler<GetAssetProfitLossReportQuery, AssetProfitLossReportDto>
{
    public async Task<AssetProfitLossReportDto> HandleAsync(GetAssetProfitLossReportQuery request, CancellationToken cancellationToken)
    {
        var asOfOn = request.AsOfOn ?? DateOnly.FromDateTime(clock.UtcNow.UtcDateTime);
        var list = await assets.ListForLedgerAsync(request.LedgerId, cancellationToken).ConfigureAwait(false);
        var lines = AssetProfitLossReportComposer.Compose(list, asOfOn);

        return new AssetProfitLossReportDto(
            request.LedgerId,
            asOfOn,
            lines.Select(l => new AssetProfitLossLineDto(
                l.AssetId, l.Name, l.CurrencyCode, l.CostBasis, l.MarketValue, l.UnrealizedGainLoss, l.RealizedGainLoss)).ToArray(),
            lines.Sum(l => l.RealizedGainLoss),
            lines.Any(l => l.UnrealizedGainLoss.HasValue) ? lines.Sum(l => l.UnrealizedGainLoss ?? 0m) : null);
    }
}

internal sealed class GetNetWorthTrendReportAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<GetNetWorthTrendReportQuery>
{
    public Task<AuthorizationResult> AuthorizeAsync(GetNetWorthTrendReportQuery request, CancellationToken cancellationToken) =>
        LedgerMembership.RequireMemberAsync(currentUser, members, request.LedgerId, cancellationToken);
}

internal sealed class GetNetWorthTrendReportQueryHandler(
    ILedgerRepository ledgers,
    INetWorthReadModel readModel) : IQueryHandler<GetNetWorthTrendReportQuery, NetWorthTrendReportDto>
{
    public async Task<NetWorthTrendReportDto> HandleAsync(GetNetWorthTrendReportQuery request, CancellationToken cancellationToken)
    {
        var ledger = await ledgers.GetByIdAsync(request.LedgerId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("Ledger", request.LedgerId);

        var dates = NetWorthTrendSampler.EnumerateMonthEnds(request.From, request.To);
        var points = new List<NetWorthTrendPointDto>(dates.Count);
        foreach (var asOfOn in dates)
        {
            var balances = await readModel
                .GetPostedFunctionalBalancesByAccountTypeAsync(request.LedgerId, asOfOn, cancellationToken)
                .ConfigureAwait(false);
            var totals = NetWorthLedgerTotals.FromAccountTypeBalances(balances);
            points.Add(new NetWorthTrendPointDto(asOfOn, totals.TotalAssets, totals.TotalLiabilities, totals.NetWorthFunctional));
        }

        return new NetWorthTrendReportDto(
            request.LedgerId,
            request.From,
            request.To,
            ledger.BaseCurrencyCode.Trim().ToUpperInvariant(),
            points);
    }
}

internal sealed class GetTaxDeductibleExpenseReportAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<GetTaxDeductibleExpenseReportQuery>
{
    public Task<AuthorizationResult> AuthorizeAsync(GetTaxDeductibleExpenseReportQuery request, CancellationToken cancellationToken) =>
        LedgerMembership.RequireMemberAsync(currentUser, members, request.LedgerId, cancellationToken);
}

internal sealed class GetTaxDeductibleExpenseReportQueryHandler(ITaxDeductibleExpenseReadModel readModel)
    : IQueryHandler<GetTaxDeductibleExpenseReportQuery, TaxDeductibleExpenseReportDto>
{
    public async Task<TaxDeductibleExpenseReportDto> HandleAsync(
        GetTaxDeductibleExpenseReportQuery request,
        CancellationToken cancellationToken)
    {
        var currency = string.IsNullOrWhiteSpace(request.CurrencyCode)
            ? null
            : request.CurrencyCode.Trim().ToUpperInvariant();

        var rows = await readModel
            .GetDeductibleExpensesAsync(request.LedgerId, request.From, request.To, currency, cancellationToken)
            .ConfigureAwait(false);

        var lines = rows.Select(r => new TaxDeductibleExpenseLineDto(
            r.TransactionId, r.OccurredOn, r.Amount, r.CurrencyCode, r.TagId, r.TagName, r.Memo)).ToArray();

        var totals = lines
            .GroupBy(l => new { l.TagId, l.TagName })
            .Select(g => new TaxDeductibleTagTotalDto(g.Key.TagId, g.Key.TagName, g.Sum(x => x.Amount)))
            .OrderBy(t => t.TagName, StringComparer.OrdinalIgnoreCase)
            .ToArray();

        return new TaxDeductibleExpenseReportDto(
            request.LedgerId,
            request.From,
            request.To,
            currency,
            lines,
            totals,
            lines.Sum(l => l.Amount));
    }
}

internal sealed class GetAsOfReportAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<GetAsOfReportQuery>
{
    public Task<AuthorizationResult> AuthorizeAsync(GetAsOfReportQuery request, CancellationToken cancellationToken) =>
        LedgerMembership.RequireMemberAsync(currentUser, members, request.LedgerId, cancellationToken);
}

internal sealed class GetAsOfReportQueryHandler(IQueryBus queries) : IQueryHandler<GetAsOfReportQuery, AsOfReportDto>
{
    public async Task<AsOfReportDto> HandleAsync(GetAsOfReportQuery request, CancellationToken cancellationToken)
    {
        var sheet = await queries.SendAsync(new GetBalanceSheetReportQuery(request.LedgerId, request.AsOfOn), cancellationToken)
            .ConfigureAwait(false);
        var assets = await queries.SendAsync(new GetAssetProfitLossReportQuery(request.LedgerId, request.AsOfOn), cancellationToken)
            .ConfigureAwait(false);
        var worth = await queries.SendAsync(
            new GetNetWorthReportQuery(request.LedgerId, request.AsOfOn, request.InflationBaseOn),
            cancellationToken).ConfigureAwait(false);

        return new AsOfReportDto(request.LedgerId, request.AsOfOn, sheet, assets, worth);
    }
}