namespace Janus.Domain.Models.Core.Aggregate.Ledgers.Repository;

/// <summary>
/// Ledger aggregate persistence port (implementation in Infrastructure).
/// </summary>
public interface ILedgerRepository
{
    /// <summary>
    /// Determines whether a ledger with the given id exists and is visible to the caller.
    /// </summary>
    /// <param name="ledgerId">Ledger identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task<bool> ExistsAsync(Guid ledgerId, CancellationToken cancellationToken = default);
}