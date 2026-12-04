namespace Janus.Application.Contracts.Assets.AddAssetLot;

public sealed record AddAssetLotRequest(
    decimal Quantity,
    decimal UnitCost,
    decimal AcquisitionFees,
    DateOnly AcquiredOn);