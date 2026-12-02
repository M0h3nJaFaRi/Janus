using Janus.Domain.Models.Core.Aggregate.Ledgers;

namespace Janus.Domain.Models.Core.Aggregate.Ledgers.Repository;

/// <summary>
/// Ledger aggregate persistence port (implementation in Infrastructure).
/// </summary>
public interface ILedgerRepository
{
    /// <summary>
    /// Determines whether a ledger with the given id exists and is visible to the caller.
    /// </summary>
    Task<bool> ExistsAsync(Guid ledgerId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Loads a ledger by id (no tracking).
    /// </summary>
    Task<Ledger?> GetByIdAsync(Guid ledgerId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Loads ledgers by id list (no tracking).
    /// </summary>
    Task<IReadOnlyList<Ledger>> ListByIdsAsync(IReadOnlyCollection<Guid> ledgerIds, CancellationToken cancellationToken = default);

    /// <summary>
    /// Stages a new ledger for insert.
    /// </summary>
    Task AddAsync(Ledger ledger, CancellationToken cancellationToken = default);

    /// <summary>
    /// Loads a ledger with change tracking for mutation.
    /// </summary>
    Task<Ledger?> GetByIdForUpdateAsync(Guid ledgerId, CancellationToken cancellationToken = default);
}