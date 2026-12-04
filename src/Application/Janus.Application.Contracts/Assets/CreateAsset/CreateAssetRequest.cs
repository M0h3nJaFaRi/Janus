using Janus.Application.Contracts.Assets;

namespace Janus.Application.Contracts.Assets.CreateAsset;

public sealed record CreateAssetRequest(
    string Name,
    AssetKindApi Kind,
    ulong AssetAccountId,
    string CurrencyCode,
    decimal Quantity,
    decimal UnitCost,
    decimal AcquisitionFees,
    DateOnly AcquiredOn,
    string? Memo,
    AssetPreciousMetalProfileInput? PreciousMetalProfile);