using Common.Application.Cqrs.Abstractions.Queries;

namespace Janus.Application.Contracts.Reporting.IncomeVsExpense;

/// <summary>RPT-02 income versus expense by Jalali month.</summary>
public sealed record GetIncomeVsExpenseReportQuery(
    Guid LedgerId,
    DateOnly From,
    DateOnly To,
    string? CurrencyCode) : IQuery<IncomeVsExpenseReportDto>;