namespace Janus.Application.Reporting.Ports;

/// <summary>Read-side rows for ledger reports (RPT-01, RPT-02).</summary>
public interface ILedgerReportReadModel
{
    Task<IReadOnlyList<ExpenseAllocationRow>> GetExpenseAllocationsAsync(
        Guid ledgerId,
        DateOnly from,
        DateOnly to,
        string? currencyCode,
        CancellationToken cancellationToken);

    Task<IReadOnlyList<IncomeExpenseMovementRow>> GetIncomeExpenseMovementsAsync(
        Guid ledgerId,
        DateOnly from,
        DateOnly to,
        string? currencyCode,
        CancellationToken cancellationToken);
}

public sealed record ExpenseAllocationRow(
    Guid TransactionId,
    DateOnly OccurredOn,
    decimal Amount,
    string CurrencyCode,
    Guid? CategoryId,
    string? CategoryName);

public sealed record IncomeExpenseMovementRow(
    DateOnly OccurredOn,
    decimal Amount,
    string CurrencyCode,
    bool IsIncome);