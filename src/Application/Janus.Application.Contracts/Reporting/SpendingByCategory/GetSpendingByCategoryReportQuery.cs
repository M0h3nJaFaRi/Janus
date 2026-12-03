using Common.Application.Cqrs.Abstractions.Queries;

namespace Janus.Application.Contracts.Reporting.SpendingByCategory;

/// <summary>RPT-01 spending by category and Jalali month.</summary>
public sealed record GetSpendingByCategoryReportQuery(
    Guid LedgerId,
    DateOnly From,
    DateOnly To,
    string? CurrencyCode) : IQuery<SpendingByCategoryReportDto>;