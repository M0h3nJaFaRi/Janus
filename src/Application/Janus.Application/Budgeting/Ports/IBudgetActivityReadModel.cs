namespace Janus.Application.Budgeting.Ports;

/// <summary>
/// Read-side expense totals per category for budget progress (BUD-01, BUD-03).
/// </summary>
public interface IBudgetActivityReadModel
{
    /// <summary>
    /// Sums classified expense splits by category for transactions in the inclusive date range.
    /// </summary>
    Task<IReadOnlyDictionary<Guid, decimal>> GetExpenseTotalsByCategoryAsync(
        Guid ledgerId,
        DateOnly fromInclusive,
        DateOnly toInclusive,
        CancellationToken cancellationToken = default);
}