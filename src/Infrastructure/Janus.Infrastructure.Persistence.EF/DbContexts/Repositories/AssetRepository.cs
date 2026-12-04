using Janus.Domain.Models.Core.Aggregate.Assets;
using Janus.Domain.Models.Core.Aggregate.Assets.Repository;
using Microsoft.EntityFrameworkCore;

namespace Janus.Infrastructure.Persistence.EF.DbContexts.Repositories;

internal sealed class AssetRepository(JanusDbContext dbContext) : IAssetRepository
{
    private IQueryable<Asset> ForLedger(Guid ledgerId) =>
        dbContext.Assets.Where(a => a.LedgerId == ledgerId);

    public Task<Asset?> GetByIdAsync(Guid ledgerId, Guid assetId, CancellationToken cancellationToken = default) =>
        ForLedger(ledgerId).AsNoTracking()
            .Include("_lots")
            .Include("_valuations")
            .Include("_disposals._allocations")
            .Include("_depreciationSchedule._periods")
            .Include("_depositInterestPlan")
            .Include("_preciousMetalProfile")
            .FirstOrDefaultAsync(a => a.Id == assetId, cancellationToken);

    public Task<Asset?> GetByIdForUpdateAsync(Guid ledgerId, Guid assetId, CancellationToken cancellationToken = default) =>
        ForLedger(ledgerId)
            .Include("_lots")
            .Include("_valuations")
            .Include("_disposals._allocations")
            .Include("_depreciationSchedule._periods")
            .Include("_depositInterestPlan")
            .Include("_preciousMetalProfile")
            .FirstOrDefaultAsync(a => a.Id == assetId, cancellationToken);

    public async Task<IReadOnlyList<Asset>> ListForLedgerAsync(Guid ledgerId, CancellationToken cancellationToken = default) =>
        await ForLedger(ledgerId).AsNoTracking()
            .Include("_lots")
            .Include("_valuations")
            .Include("_disposals._allocations")
            .Include("_depreciationSchedule._periods")
            .Include("_depositInterestPlan")
            .Include("_preciousMetalProfile")
            .OrderBy(a => a.Name)
            .ToListAsync(cancellationToken);

    public async Task AddAsync(Asset asset, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(asset);
        await dbContext.Assets.AddAsync(asset, cancellationToken);
    }
}