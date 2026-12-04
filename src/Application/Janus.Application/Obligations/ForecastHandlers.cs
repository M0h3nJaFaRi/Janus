using Common.Application.Authorization.Abstraction;
using Common.Application.Authorization.Contracts;
using Common.Application.Cqrs.Abstractions.Queries.Handler;
using Common.Domain.Exceptions.Adapters;
using Framework.Time;
using Janus.Application.Contracts.Obligations.CashFlow;
using Janus.Application.Ledgers;
using Janus.Application.Obligations.Ports;
using Janus.Domain.Models.Core.Aggregate.Ledgers.Repository;
using Janus.Domain.Models.Core.Aggregate.Obligations.Enums;
using Janus.Domain.Models.Core.Aggregate.Obligations.Repository;
using Janus.Domain.Models.Core.Services;

namespace Janus.Application.Obligations;

internal sealed class GetCashFlowForecastAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<GetCashFlowForecastQuery>
{
    public Task<AuthorizationResult> AuthorizeAsync(GetCashFlowForecastQuery request, CancellationToken cancellationToken) =>
        LedgerMembership.RequireMemberAsync(currentUser, members, request.LedgerId, cancellationToken);
}

internal sealed class GetCashFlowForecastQueryHandler(
    ILedgerRepository ledgers,
    IObligationRepository obligations,
    ICashFlowForecastReadModel forecastReadModel,
    ISystemClock clock) : IQueryHandler<GetCashFlowForecastQuery, CashFlowForecastDto>
{
    public async Task<CashFlowForecastDto> HandleAsync(GetCashFlowForecastQuery request, CancellationToken cancellationToken)
    {
        var ledger = await ledgers.GetByIdAsync(request.LedgerId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("Ledger", request.LedgerId);

        var asOfOn = request.AsOfOn ?? DateOnly.FromDateTime(clock.UtcNow.UtcDateTime);
        var horizonDays = request.HorizonDays ?? CashFlowForecastEngine.DefaultHorizonDays;
        var horizonEnd = asOfOn.AddDays(horizonDays);

        var converter = new ForecastFunctionalConverter(
            ledger.BaseCurrencyCode,
            ledger.Id,
            clock.UtcNow,
            []);

        decimal ToFunctional(decimal amount, string currencyCode) => converter.ToFunctional(amount, currencyCode);

        var movements = new List<CashFlowForecastMovement>();
        var obligationRows = await obligations.ListForCashFlowForecastAsync(request.LedgerId, cancellationToken).ConfigureAwait(false);
        foreach (var obligation in obligationRows)
        {
            movements.AddRange(ObligationCashFlowProjection.Resolve(obligation, asOfOn, horizonEnd, ToFunctional));
        }

        var recurring = await forecastReadModel.ListPendingRecurringAsync(request.LedgerId, asOfOn, horizonEnd, cancellationToken)
            .ConfigureAwait(false);
        foreach (var row in recurring)
        {
            var movement = RecurringCashFlowProjection.ToMovement(row, ToFunctional);
            if (movement is { } item)
                movements.Add(item);
        }

        if (request.IncludeBudgetOverlay)
        {
            var overlays = await forecastReadModel.ListBudgetOverlayOutflowsAsync(request.LedgerId, asOfOn, horizonEnd, cancellationToken)
                .ConfigureAwait(false);
            foreach (var overlay in overlays)
            {
                var functional = ToFunctional(overlay.PlannedOutflow, overlay.CurrencyCode);
                movements.Add(new CashFlowForecastMovement(
                    overlay.PeriodId,
                    CashFlowSourceKind.BudgetEnvelope,
                    ObligationDirection.Payable,
                    CashFlowCertainty.Probable,
                    overlay.EndOn,
                    -functional,
                    "Budget planned"));
            }
        }

        var opening = await forecastReadModel.GetOpeningLiquidBalanceFunctionalAsync(request.LedgerId, cancellationToken)
            .ConfigureAwait(false);

        var result = CashFlowForecastEngine.Build(asOfOn, horizonDays, ledger.BaseCurrencyCode, opening, movements);
        return ForecastMapping.ToDto(result);
    }
}

internal sealed class GetLedgerChequesRasGiriAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<GetLedgerChequesRasGiriQuery>
{
    public Task<AuthorizationResult> AuthorizeAsync(GetLedgerChequesRasGiriQuery request, CancellationToken cancellationToken) =>
        LedgerMembership.RequireMemberAsync(currentUser, members, request.LedgerId, cancellationToken);
}

internal sealed class GetLedgerChequesRasGiriQueryHandler(
    IObligationRepository obligations,
    ISystemClock clock) : IQueryHandler<GetLedgerChequesRasGiriQuery, RasGiriResultDto>
{
    public async Task<RasGiriResultDto> HandleAsync(GetLedgerChequesRasGiriQuery request, CancellationToken cancellationToken)
    {
        var referenceOn = request.ReferenceOn ?? DateOnly.FromDateTime(clock.UtcNow.UtcDateTime);
        var issued = await obligations.ListIssuedChequesAsync(request.LedgerId, cancellationToken).ConfigureAwait(false);
        var received = await obligations.ListReceivedChequesAsync(request.LedgerId, cancellationToken).ConfigureAwait(false);

        var items = issued.Concat(received)
            .SelectMany(ObligationCashFlowProjection.RasGiriItems)
            .ToList();

        if (items.Count == 0)
            throw new InvalidOperationException("No open cheques are available for رأس‌گیری.");

        var result = RasGiriCalculator.Compute(items, referenceOn);
        return ForecastMapping.ToDto(result, items);
    }
}

internal sealed class GetObligationsRasGiriAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<GetObligationsRasGiriQuery>
{
    public Task<AuthorizationResult> AuthorizeAsync(GetObligationsRasGiriQuery request, CancellationToken cancellationToken) =>
        LedgerMembership.RequireMemberAsync(currentUser, members, request.LedgerId, cancellationToken);
}

internal sealed class GetObligationsRasGiriQueryHandler(IObligationRepository obligations)
    : IQueryHandler<GetObligationsRasGiriQuery, RasGiriResultDto>
{
    public async Task<RasGiriResultDto> HandleAsync(GetObligationsRasGiriQuery request, CancellationToken cancellationToken)
    {
        var items = new List<RasGiriCalculator.RasGiriItem>();
        foreach (var obligationId in request.ObligationIds.Distinct())
        {
            var obligation = await obligations.GetByIdForReminderRefreshAsync(request.LedgerId, obligationId, cancellationToken)
                .ConfigureAwait(false)
                ?? throw new NotFoundException("Obligation", obligationId);

            items.AddRange(ObligationCashFlowProjection.RasGiriItems(obligation));
        }

        if (items.Count == 0)
            throw new InvalidOperationException("No open cheque lines matched the selection.");

        var result = RasGiriCalculator.Compute(items, request.ReferenceOn);
        return ForecastMapping.ToDto(result, items);
    }
}