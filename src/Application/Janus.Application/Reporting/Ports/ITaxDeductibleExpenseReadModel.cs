namespace Janus.Application.Reporting.Ports;

/// <summary>RPT-07 rows: expenses tagged with tax-deductible tags.</summary>
public interface ITaxDeductibleExpenseReadModel
{
    Task<IReadOnlyList<TaxDeductibleExpenseRow>> GetDeductibleExpensesAsync(
        Guid ledgerId,
        DateOnly from,
        DateOnly to,
        string? currencyCode,
        CancellationToken cancellationToken);
}

public sealed record TaxDeductibleExpenseRow(
    Guid TransactionId,
    DateOnly OccurredOn,
    decimal Amount,
    string CurrencyCode,
    Guid TagId,
    string TagName,
    string? Memo);