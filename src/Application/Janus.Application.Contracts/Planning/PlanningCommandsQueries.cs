using Common.Application.Authorization.Abstraction;
using Common.Application.Cqrs.Abstractions.Commands;
using Common.Application.Cqrs.Abstractions.Queries;

namespace Janus.Application.Contracts.Planning;

public sealed record GetSafeToSpendQuery(
    Guid LedgerId,
    decimal? ObligationsDueBeforeNextIncome,
    decimal? MandatoryBudgetRemaining,
    int? DaysUntilNextIncome) : IQuery<SafeToSpendDto>;

public sealed record SimulateLoanQuery(
    decimal Principal,
    decimal AnnualNominalRatePercent,
    int TermMonths,
    decimal PrepaymentAmount,
    int PrepaymentAfterMonth) : IQuery<LoanSimulationDto>, IAllowAnonymous;

public sealed record PlanDebtPayoffQuery(
    string Strategy,
    IReadOnlyList<DebtPayoffDebtInputDto> Debts,
    DateOnly StartOn,
    decimal ExtraPaymentPerMonth) : IQuery<DebtPayoffPlanDto>, IAllowAnonymous;

public sealed record DebtPayoffDebtInputDto(string Name, decimal Balance, decimal AnnualRatePercent, decimal MinimumPayment);

public sealed record CreatePlanningWishlistItemCommand(
    Guid LedgerId,
    string Title,
    decimal TargetAmount,
    string CurrencyCode,
    int PriorityOrder,
    DateOnly? TargetOn) : ICommand<PlanningWishlistItemDto>;

public sealed record ListPlanningWishlistItemsQuery(Guid LedgerId, bool IncludePurchased) : IQuery<IReadOnlyList<PlanningWishlistItemDto>>;

public sealed record GetIrregularIncomeSmoothingQuery(Guid LedgerId, int WindowMonths) : IQuery<IrregularIncomeSmoothingDto>;

public sealed record RunWhatIfScenarioQuery(
    Guid LedgerId,
    int HorizonDays,
    IReadOnlyList<WhatIfAdjustmentDto> Adjustments) : IQuery<WhatIfScenarioDto>;

public sealed record WhatIfAdjustmentDto(decimal DeltaFunctionalAmount, DateOnly EffectiveOn);