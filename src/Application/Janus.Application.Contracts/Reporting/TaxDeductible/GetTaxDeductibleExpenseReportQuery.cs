using Common.Application.Cqrs.Abstractions.Queries;

namespace Janus.Application.Contracts.Reporting.TaxDeductible;

/// <summary>RPT-07 expenses linked to tax-deductible tags.</summary>
public sealed record GetTaxDeductibleExpenseReportQuery(
    Guid LedgerId,
    DateOnly From,
    DateOnly To,
    string? CurrencyCode) : IQuery<TaxDeductibleExpenseReportDto>;