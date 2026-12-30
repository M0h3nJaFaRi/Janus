namespace Janus.Application.Contracts.Planning;

public sealed record SafeToSpendDto(decimal DailyAllowance, decimal TotalAvailable, int DaysUntilNextIncome, string FormulaDescription);

public sealed record LoanSimulationDto(
    decimal MonthlyPayment,
    decimal EffectiveAnnualRatePercent,
    int MonthsToPayOff,
    IReadOnlyList<LoanSimulationScheduleRowDto> Schedule);

public sealed record LoanSimulationScheduleRowDto(int MonthIndex, decimal Payment, decimal Interest, decimal Principal, decimal Balance);

public sealed record DebtPayoffPlanDto(
    string Strategy,
    DateOnly ProjectedDebtFreeOn,
    int MonthsToDebtFree,
    IReadOnlyList<DebtPayoffMonthDto> Timeline);

public sealed record DebtPayoffMonthDto(int MonthIndex, IReadOnlyList<decimal> RemainingBalances, decimal TotalPaid);

public sealed record PlanningWishlistItemDto(
    Guid Id,
    string Title,
    decimal TargetAmount,
    string CurrencyCode,
    int PriorityOrder,
    DateOnly? TargetOn,
    bool IsPurchased);

public sealed record IrregularIncomeSmoothingDto(decimal SmoothedMonthlyIncome, int WindowMonths);

public sealed record WhatIfScenarioDto(
    decimal OpeningLiquidBalance,
    decimal LowestBalance,
    DateOnly? LowestBalanceOn,
    int AdjustmentCount);