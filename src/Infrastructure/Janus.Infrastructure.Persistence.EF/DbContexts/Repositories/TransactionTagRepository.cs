using Janus.Domain.Models.Core.Aggregate.Tags;
using Janus.Domain.Models.Core.Aggregate.Tags.Repository;
using Microsoft.EntityFrameworkCore;

namespace Janus.Infrastructure.Persistence.EF.DbContexts.Repositories;

internal sealed class TransactionTagRepository(JanusDbContext dbContext) : ITransactionTagRepository
{
    public Task<TransactionTag?> GetByIdAsync(Guid ledgerId, Guid tagId, CancellationToken cancellationToken = default) =>
        dbContext.TransactionTags.AsNoTracking()
            .FirstOrDefaultAsync(t => t.LedgerId == ledgerId && t.Id == tagId, cancellationToken);

    public Task<TransactionTag?> GetByNameAsync(Guid ledgerId, string name, CancellationToken cancellationToken = default) =>
        dbContext.TransactionTags.AsNoTracking()
            .FirstOrDefaultAsync(t => t.LedgerId == ledgerId && t.Name == name.Trim(), cancellationToken);

    public async Task<IReadOnlyList<TransactionTag>> ListForLedgerAsync(Guid ledgerId, CancellationToken cancellationToken = default) =>
        await dbContext.TransactionTags.AsNoTracking()
            .Where(t => t.LedgerId == ledgerId)
            .OrderBy(t => t.Name)
            .ToListAsync(cancellationToken);

    public async Task AddAsync(TransactionTag tag, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(tag);
        await dbContext.TransactionTags.AddAsync(tag, cancellationToken);
    }

    public Task<TransactionTag?> GetByIdForUpdateAsync(Guid ledgerId, Guid tagId, CancellationToken cancellationToken = default) =>
        dbContext.TransactionTags.FirstOrDefaultAsync(t => t.LedgerId == ledgerId && t.Id == tagId, cancellationToken);
}