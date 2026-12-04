using Janus.Domain.Models.Core.Aggregate.Assets.Entities;
using Janus.Domain.Models.Core.Aggregate.Assets.Enums;
using Janus.Domain.Models.Core.Aggregate.Assets.Repository;
using Microsoft.EntityFrameworkCore;

namespace Janus.Infrastructure.Persistence.EF.DbContexts.Repositories;

internal sealed class AssetDepositInterestAccrualRepository(JanusDbContext dbContext) : IAssetDepositInterestAccrualRepository
{
    public Task<AssetDepositInterestAccrual?> GetByIdForUpdateAsync(Guid ledgerId, Guid accrualId, CancellationToken cancellationToken = default) =>
        dbContext.AssetDepositInterestAccruals.FirstOrDefaultAsync(a => a.LedgerId == ledgerId && a.Id == accrualId, cancellationToken);

    public async Task<IReadOnlyList<AssetDepositInterestAccrual>> ListDuePendingAsync(DateOnly inclusiveThrough, CancellationToken cancellationToken = default) =>
        await dbContext.AssetDepositInterestAccruals
            .Where(a => a.Status == AssetDepositInterestAccrualStatus.Pending && a.PeriodEndOn <= inclusiveThrough)
            .OrderBy(a => a.PeriodEndOn)
            .ToListAsync(cancellationToken);

    public async Task<bool> TryAddPendingAsync(AssetDepositInterestAccrual accrual, CancellationToken cancellationToken = default)
    {
        var exists = await dbContext.AssetDepositInterestAccruals.AsNoTracking()
            .AnyAsync(a => a.AssetId == accrual.AssetId && a.PeriodEndOn == accrual.PeriodEndOn, cancellationToken)
            .ConfigureAwait(false);
        if (exists)
            return false;

        try
        {
            await dbContext.AssetDepositInterestAccruals.AddAsync(accrual, cancellationToken).ConfigureAwait(false);
            await dbContext.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            return true;
        }
        catch (DbUpdateException)
        {
            dbContext.Entry(accrual).State = EntityState.Detached;
            return false;
        }
    }

    public async Task<IReadOnlyList<AssetDepositInterestPlan>> ListActivePlansAsync(CancellationToken cancellationToken = default) =>
        await (
            from plan in dbContext.Set<AssetDepositInterestPlan>()
            join asset in dbContext.Assets on plan.AssetId equals asset.Id
            where plan.IsActive && asset.Kind == AssetKind.Deposit
            select plan).AsNoTracking().ToListAsync(cancellationToken);
}