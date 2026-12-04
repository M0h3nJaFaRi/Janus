using Common.Application.Cqrs.Abstractions.Commands;
using Janus.Application.Contracts.Assets;

namespace Janus.Application.Contracts.Assets.AddAssetLot;

public sealed record AddAssetLotCommand(
    Guid LedgerId,
    Guid AssetId,
    decimal Quantity,
    decimal UnitCost,
    decimal AcquisitionFees,
    DateOnly AcquiredOn,
    Guid IdempotencyId) : IIdempotentCommand<AssetDto>;