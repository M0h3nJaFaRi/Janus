using Common.Application.Cqrs.Abstractions.Queries;

namespace Janus.Application.Contracts.Reporting.PeriodComparison;

/// <summary>RPT-03: compare income, expense, and budget totals across budget periods.</summary>
public sealed record GetBudgetPeriodComparisonReportQuery(
    Guid LedgerId,
    IReadOnlyList<Guid> PeriodIds,
    string? CurrencyCode) : IQuery<BudgetPeriodComparisonReportDto>;