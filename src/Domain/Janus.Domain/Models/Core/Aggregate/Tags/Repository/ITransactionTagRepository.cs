using Janus.Domain.Models.Core.Aggregate.Tags;

namespace Janus.Domain.Models.Core.Aggregate.Tags.Repository;

public interface ITransactionTagRepository
{
    Task<TransactionTag?> GetByIdAsync(Guid ledgerId, Guid tagId, CancellationToken cancellationToken = default);

    Task<TransactionTag?> GetByNameAsync(Guid ledgerId, string name, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<TransactionTag>> ListForLedgerAsync(Guid ledgerId, CancellationToken cancellationToken = default);

    Task AddAsync(TransactionTag tag, CancellationToken cancellationToken = default);

    Task<TransactionTag?> GetByIdForUpdateAsync(Guid ledgerId, Guid tagId, CancellationToken cancellationToken = default);
}