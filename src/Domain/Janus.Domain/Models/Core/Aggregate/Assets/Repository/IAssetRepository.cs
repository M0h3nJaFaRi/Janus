using Janus.Domain.Models.Core.Aggregate.Assets;

namespace Janus.Domain.Models.Core.Aggregate.Assets.Repository;

/// <summary>Persistence port for asset register aggregates.</summary>
public interface IAssetRepository
{
    Task AddAsync(Asset asset, CancellationToken cancellationToken = default);

    Task<Asset?> GetByIdAsync(Guid ledgerId, Guid assetId, CancellationToken cancellationToken = default);

    Task<Asset?> GetByIdForUpdateAsync(Guid ledgerId, Guid assetId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Asset>> ListForLedgerAsync(Guid ledgerId, CancellationToken cancellationToken = default);
}