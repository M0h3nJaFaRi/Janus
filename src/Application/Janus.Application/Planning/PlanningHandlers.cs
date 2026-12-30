using Common.Application.Authorization.Abstraction;
using Common.Application.Authorization.Contracts;
using Common.Application.Cqrs.Abstractions.Commands.Handler;
using Common.Application.Cqrs.Abstractions.Queries.Handler;
using Framework.Time;
using Janus.Application.Collaboration;
using Janus.Application.Contracts.Planning;
using Janus.Application.Contracts.Persistence;
using Janus.Application.Obligations.Ports;
using Janus.Application.Planning.Ports;
using Janus.Domain.Models.Core.Aggregate.Ledgers.Repository;
using Janus.Domain.Models.Core.Aggregate.Planning;
using Janus.Domain.Models.Core.Aggregate.Planning.Repository;
using Janus.Domain.Models.Core.Collaboration;
using Janus.Domain.Models.Core.Services.Planning;
using Janus.Domain.Models.Core.ValueObjects;

namespace Janus.Application.Planning;

internal static class PlanningAuthorization
{
    public static Task<AuthorizationResult> RequirePlanningAsync(
        ICurrentUserAccessor currentUser,
        ILedgerMemberRepository members,
        Guid ledgerId,
        CancellationToken cancellationToken) =>
        CollaborationAuthorization.RequirePermissionAsync(
            currentUser, members, ledgerId, LedgerPermission.ExecutePlanningReadModels, cancellationToken);
}

internal sealed class GetSafeToSpendQueryHandler(
    ICashFlowForecastReadModel forecastReadModel) : IQueryHandler<GetSafeToSpendQuery, SafeToSpendDto>
{
    public async Task<SafeToSpendDto> HandleAsync(GetSafeToSpendQuery request, CancellationToken cancellationToken)
    {
        var liquid = await forecastReadModel.GetOpeningLiquidBalanceFunctionalAsync(request.LedgerId, cancellationToken).ConfigureAwait(false);
        var result = SafeToSpendCalculator.Compute(new SafeToSpendCalculator.Input(
            liquid,
            request.ObligationsDueBeforeNextIncome ?? 0m,
            request.MandatoryBudgetRemaining ?? 0m,
            request.DaysUntilNextIncome ?? 30));

        return new SafeToSpendDto(result.DailyAllowance, result.TotalAvailable, result.DaysUntilNextIncome, result.FormulaDescription);
    }
}

internal sealed class SimulateLoanQueryHandler : IQueryHandler<SimulateLoanQuery, LoanSimulationDto>
{
    public Task<LoanSimulationDto> HandleAsync(SimulateLoanQuery request, CancellationToken cancellationToken)
    {
        var result = LoanAmortizationSimulator.Simulate(
            new LoanAmortizationSimulator.Input(
                request.Principal,
                request.AnnualNominalRatePercent,
                request.TermMonths,
                request.PrepaymentAmount,
                request.PrepaymentAfterMonth));

        var dto = new LoanSimulationDto(
            result.MonthlyPayment,
            result.EffectiveAnnualRatePercent,
            result.MonthsToPayOff,
            result.Schedule.Select(s => new LoanSimulationScheduleRowDto(s.MonthIndex, s.Payment, s.Interest, s.Principal, s.Balance)).ToList());

        return Task.FromResult(dto);
    }
}

internal sealed class PlanDebtPayoffQueryHandler : IQueryHandler<PlanDebtPayoffQuery, DebtPayoffPlanDto>
{
    public Task<DebtPayoffPlanDto> HandleAsync(PlanDebtPayoffQuery request, CancellationToken cancellationToken)
    {
        var strategy = string.Equals(request.Strategy, "avalanche", StringComparison.OrdinalIgnoreCase)
            ? DebtPayoffPlanner.Strategy.Avalanche
            : DebtPayoffPlanner.Strategy.Snowball;

        var debts = request.Debts.Select(d => new DebtPayoffPlanner.DebtLine(d.Name, d.Balance, d.AnnualRatePercent, d.MinimumPayment)).ToList();
        var result = DebtPayoffPlanner.Plan(strategy, debts, request.StartOn, request.ExtraPaymentPerMonth);

        return Task.FromResult(new DebtPayoffPlanDto(
            strategy.ToString(),
            result.ProjectedDebtFreeOn,
            result.MonthsToDebtFree,
            result.Timeline.Select(t => new DebtPayoffMonthDto(t.MonthIndex, t.RemainingBalances, t.TotalPaid)).ToList()));
    }
}

internal sealed class CreatePlanningWishlistItemCommandHandler(
    IPlanningWishlistRepository wishlist,
    IJanusUnitOfWork unitOfWork) : ICommandHandler<CreatePlanningWishlistItemCommand, PlanningWishlistItemDto>
{
    public async Task<PlanningWishlistItemDto> HandleAsync(CreatePlanningWishlistItemCommand request, CancellationToken cancellationToken)
    {
        var row = PlanningWishlistItem.Create(
            Guid.CreateVersion7(),
            request.LedgerId,
            request.Title,
            Money.Create(request.TargetAmount, request.CurrencyCode),
            request.PriorityOrder,
            request.TargetOn);

        await wishlist.AddAsync(row, cancellationToken).ConfigureAwait(false);
        await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        return new PlanningWishlistItemDto(
            row.Id, row.Title, row.TargetAmount.Amount, row.TargetAmount.Currency.Value, row.PriorityOrder, row.TargetOn, row.IsPurchased);
    }
}

internal sealed class ListPlanningWishlistItemsQueryHandler(IPlanningWishlistRepository wishlist)
    : IQueryHandler<ListPlanningWishlistItemsQuery, IReadOnlyList<PlanningWishlistItemDto>>
{
    public async Task<IReadOnlyList<PlanningWishlistItemDto>> HandleAsync(
        ListPlanningWishlistItemsQuery request,
        CancellationToken cancellationToken)
    {
        var rows = await wishlist.ListAsync(request.LedgerId, request.IncludePurchased, cancellationToken).ConfigureAwait(false);
        return rows.Select(r => new PlanningWishlistItemDto(
            r.Id, r.Title, r.TargetAmount.Amount, r.TargetAmount.Currency.Value, r.PriorityOrder, r.TargetOn, r.IsPurchased)).ToList();
    }
}

internal sealed class GetIrregularIncomeSmoothingQueryHandler(IPlanningInsightsReadModel insights, ISystemClock clock)
    : IQueryHandler<GetIrregularIncomeSmoothingQuery, IrregularIncomeSmoothingDto>
{
    public async Task<IrregularIncomeSmoothingDto> HandleAsync(GetIrregularIncomeSmoothingQuery request, CancellationToken cancellationToken)
    {
        var to = DateOnly.FromDateTime(clock.UtcNow.UtcDateTime);
        var from = to.AddMonths(-request.WindowMonths);
        var (income, _) = await insights.GetPeriodTotalsAsync(request.LedgerId, from, to, cancellationToken).ConfigureAwait(false);
        var smoothed = IrregularIncomeSmoother.ComputeSmoothedMonthlyIncome([income], request.WindowMonths);
        return new IrregularIncomeSmoothingDto(smoothed, request.WindowMonths);
    }
}

internal sealed class RunWhatIfScenarioQueryHandler(
    ILedgerRepository ledgers,
    ICashFlowForecastReadModel forecastReadModel,
    ISystemClock clock) : IQueryHandler<RunWhatIfScenarioQuery, WhatIfScenarioDto>
{
    public async Task<WhatIfScenarioDto> HandleAsync(RunWhatIfScenarioQuery request, CancellationToken cancellationToken)
    {
        var ledger = await ledgers.GetByIdAsync(request.LedgerId, cancellationToken).ConfigureAwait(false)
            ?? throw new InvalidOperationException("Ledger not found.");

        var asOf = DateOnly.FromDateTime(clock.UtcNow.UtcDateTime);
        var opening = await forecastReadModel.GetOpeningLiquidBalanceFunctionalAsync(request.LedgerId, cancellationToken).ConfigureAwait(false);
        var adjustments = request.Adjustments
            .Select((a, i) => new WhatIfScenarioRunner.Adjustment(Guid.CreateVersion7(), a.DeltaFunctionalAmount, a.EffectiveOn))
            .ToList();

        var result = WhatIfScenarioRunner.Run(asOf, request.HorizonDays, ledger.BaseCurrencyCode, opening, [], adjustments);
        return new WhatIfScenarioDto(opening, result.LowestBalance, result.LowestBalanceOn, adjustments.Count);
    }
}