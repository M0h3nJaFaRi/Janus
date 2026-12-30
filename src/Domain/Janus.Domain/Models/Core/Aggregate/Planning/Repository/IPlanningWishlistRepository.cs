using Janus.Domain.Models.Core.Aggregate.Planning;

namespace Janus.Domain.Models.Core.Aggregate.Planning.Repository;

public interface IPlanningWishlistRepository
{
    Task AddAsync(PlanningWishlistItem item, CancellationToken cancellationToken = default);

    Task<PlanningWishlistItem?> GetByIdForUpdateAsync(Guid ledgerId, Guid itemId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<PlanningWishlistItem>> ListAsync(Guid ledgerId, bool includePurchased, CancellationToken cancellationToken = default);
}