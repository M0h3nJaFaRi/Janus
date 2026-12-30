using Janus.Domain.Models.Core.Aggregate.Planning;
using Janus.Domain.Models.Core.Aggregate.Planning.Repository;
using Microsoft.EntityFrameworkCore;

namespace Janus.Infrastructure.Persistence.EF.DbContexts.Repositories;

internal sealed class PlanningWishlistRepository(JanusDbContext dbContext) : IPlanningWishlistRepository
{
    public async Task AddAsync(PlanningWishlistItem item, CancellationToken cancellationToken = default) =>
        await dbContext.PlanningWishlistItems.AddAsync(item, cancellationToken).ConfigureAwait(false);

    public Task<PlanningWishlistItem?> GetByIdForUpdateAsync(Guid ledgerId, Guid itemId, CancellationToken cancellationToken = default) =>
        dbContext.PlanningWishlistItems.FirstOrDefaultAsync(i => i.LedgerId == ledgerId && i.Id == itemId, cancellationToken);

    public async Task<IReadOnlyList<PlanningWishlistItem>> ListAsync(Guid ledgerId, bool includePurchased, CancellationToken cancellationToken = default) =>
        await dbContext.PlanningWishlistItems.AsNoTracking()
            .Where(i => i.LedgerId == ledgerId && (includePurchased || !i.IsPurchased))
            .OrderBy(i => i.PriorityOrder)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);
}