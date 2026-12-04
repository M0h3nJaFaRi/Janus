namespace Janus.Application.Contracts.Reporting.TaxDeductible;

public sealed record TaxDeductibleExpenseLineDto(
    Guid TransactionId,
    DateOnly OccurredOn,
    decimal Amount,
    string CurrencyCode,
    Guid TagId,
    string TagName,
    string? Memo);

public sealed record TaxDeductibleTagTotalDto(Guid TagId, string TagName, decimal TotalAmount);

public sealed record TaxDeductibleExpenseReportDto(
    Guid LedgerId,
    DateOnly From,
    DateOnly To,
    string? CurrencyCode,
    IReadOnlyList<TaxDeductibleExpenseLineDto> Lines,
    IReadOnlyList<TaxDeductibleTagTotalDto> TotalsByTag,
    decimal GrandTotal);