namespace Janus.Domain.Models.Core.Aggregate.Ledgers.Repository;

/// <summary>
/// Ledger aggregate persistence port (implementation in Infrastructure).
/// </summary>
public interface ILedgerRepository
{
    Task<bool> ExistsAsync(Guid ledgerId, CancellationToken cancellationToken = default);
}