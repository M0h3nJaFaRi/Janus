using Janus.Domain.Models.Core.Aggregate.Categories;

namespace Janus.Domain.Models.Core.Aggregate.Categories.Repository;

public interface ITransactionCategoryRepository
{
    Task<TransactionCategory?> GetByIdAsync(Guid ledgerId, Guid categoryId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<TransactionCategory>> ListForLedgerAsync(Guid ledgerId, CancellationToken cancellationToken = default);

    Task AddAsync(TransactionCategory category, CancellationToken cancellationToken = default);

    Task<TransactionCategory?> GetByIdForUpdateAsync(Guid ledgerId, Guid categoryId, CancellationToken cancellationToken = default);
}