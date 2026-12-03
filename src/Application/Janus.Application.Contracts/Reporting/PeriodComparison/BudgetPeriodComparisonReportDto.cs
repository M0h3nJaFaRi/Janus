namespace Janus.Application.Contracts.Reporting.PeriodComparison;

public sealed record BudgetPeriodComparisonReportDto(
    Guid LedgerId,
    string? CurrencyCode,
    Guid BaselinePeriodId,
    IReadOnlyList<BudgetPeriodComparisonRowDto> Periods);

public sealed record BudgetPeriodComparisonRowDto(
    Guid PeriodId,
    int JalaliYear,
    int JalaliMonth,
    DateOnly StartOn,
    DateOnly EndOn,
    decimal Income,
    decimal Expense,
    decimal Net,
    decimal BudgetPlanned,
    decimal BudgetVariance,
    bool IsBaseline,
    BudgetPeriodComparisonDeltaDto? DeltaFromBaseline);

public sealed record BudgetPeriodComparisonDeltaDto(
    decimal Income,
    decimal Expense,
    decimal Net,
    decimal BudgetPlanned,
    decimal BudgetVariance);