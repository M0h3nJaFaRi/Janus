using Janus.Domain.Models.Core.Aggregate.LedgerTransactions;

namespace Janus.Domain.Models.Core.Aggregate.LedgerTransactions.Repository;

/// <summary>
/// User-facing transaction facade persistence port.
/// </summary>
public interface ILedgerTransactionRepository
{
  Task AddAsync(LedgerTransaction transaction, CancellationToken cancellationToken = default);

  Task<LedgerTransaction?> GetByIdAsync(Guid ledgerId, Guid transactionId, CancellationToken cancellationToken = default);

  Task<LedgerTransaction?> GetByIdForUpdateAsync(Guid ledgerId, Guid transactionId, CancellationToken cancellationToken = default);

  Task<IReadOnlyList<LedgerTransaction>> ListForLedgerAsync(Guid ledgerId, CancellationToken cancellationToken = default);

  Task<IReadOnlyList<LedgerTransaction>> ListForPrimaryAccountThroughAsync(
    Guid ledgerId,
    ulong primaryAccountId,
    DateOnly throughOn,
    CancellationToken cancellationToken = default);
}