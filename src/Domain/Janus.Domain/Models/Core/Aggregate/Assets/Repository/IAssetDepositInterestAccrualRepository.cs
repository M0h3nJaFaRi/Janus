using Janus.Domain.Models.Core.Aggregate.Assets.Entities;

namespace Janus.Domain.Models.Core.Aggregate.Assets.Repository;

/// <summary>Persistence port for deposit interest accrual slices.</summary>
public interface IAssetDepositInterestAccrualRepository
{
    Task<AssetDepositInterestAccrual?> GetByIdForUpdateAsync(Guid ledgerId, Guid accrualId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<AssetDepositInterestAccrual>> ListDuePendingAsync(DateOnly inclusiveThrough, CancellationToken cancellationToken = default);

    Task<bool> TryAddPendingAsync(AssetDepositInterestAccrual accrual, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<AssetDepositInterestPlan>> ListActivePlansAsync(CancellationToken cancellationToken = default);
}