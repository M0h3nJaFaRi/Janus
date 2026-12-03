using Janus.Domain.Models.Core.Aggregate.Categories;
using Janus.Domain.Models.Core.Aggregate.Categories.Repository;
using Microsoft.EntityFrameworkCore;

namespace Janus.Infrastructure.Persistence.EF.DbContexts.Repositories;

internal sealed class TransactionCategoryRepository(JanusDbContext dbContext) : ITransactionCategoryRepository
{
    public Task<TransactionCategory?> GetByIdAsync(Guid ledgerId, Guid categoryId, CancellationToken cancellationToken = default) =>
        dbContext.TransactionCategories.AsNoTracking()
            .FirstOrDefaultAsync(c => c.LedgerId == ledgerId && c.Id == categoryId, cancellationToken);

    public async Task<IReadOnlyList<TransactionCategory>> ListForLedgerAsync(Guid ledgerId, CancellationToken cancellationToken = default) =>
        await dbContext.TransactionCategories.AsNoTracking()
            .Where(c => c.LedgerId == ledgerId)
            .OrderBy(c => c.SortOrder)
            .ThenBy(c => c.Name)
            .ToListAsync(cancellationToken);

    public async Task AddAsync(TransactionCategory category, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(category);
        await dbContext.TransactionCategories.AddAsync(category, cancellationToken);
    }

    public Task<TransactionCategory?> GetByIdForUpdateAsync(Guid ledgerId, Guid categoryId, CancellationToken cancellationToken = default) =>
        dbContext.TransactionCategories.FirstOrDefaultAsync(c => c.LedgerId == ledgerId && c.Id == categoryId, cancellationToken);
}