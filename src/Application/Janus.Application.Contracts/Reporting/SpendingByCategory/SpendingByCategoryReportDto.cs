namespace Janus.Application.Contracts.Reporting.SpendingByCategory;

public sealed record SpendingByCategoryReportDto(
    Guid LedgerId,
    DateOnly From,
    DateOnly To,
    string? CurrencyCode,
    IReadOnlyList<SpendingByCategoryMonthRowDto> Rows);

public sealed record SpendingByCategoryMonthRowDto(
    int JalaliYear,
    int JalaliMonth,
    Guid? CategoryId,
    string CategoryName,
    string CurrencyCode,
    decimal Amount);