namespace Janus.Application.Contracts.Assets.DisposeAsset;

public sealed record DisposeAssetRequest(
    DateOnly DisposedOn,
    decimal Quantity,
    decimal GrossProceeds,
    decimal DisposalFees);