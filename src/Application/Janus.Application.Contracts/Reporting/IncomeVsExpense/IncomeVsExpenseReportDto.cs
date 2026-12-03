namespace Janus.Application.Contracts.Reporting.IncomeVsExpense;

public sealed record IncomeVsExpenseReportDto(
    Guid LedgerId,
    DateOnly From,
    DateOnly To,
    string? CurrencyCode,
    IReadOnlyList<IncomeVsExpenseMonthRowDto> Rows);

public sealed record IncomeVsExpenseMonthRowDto(
    int JalaliYear,
    int JalaliMonth,
    string CurrencyCode,
    decimal Income,
    decimal Expense,
    decimal Net);