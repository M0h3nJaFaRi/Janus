using Common.Application.Cqrs.Abstractions.Commands;
using Janus.Application.Contracts.Assets;

namespace Janus.Application.Contracts.Assets.CreateAsset;

public sealed record CreateAssetCommand(
    Guid LedgerId,
    string Name,
    AssetKindApi Kind,
    ulong AssetAccountId,
    string CurrencyCode,
    decimal Quantity,
    decimal UnitCost,
    decimal AcquisitionFees,
    DateOnly AcquiredOn,
    string? Memo,
    AssetPreciousMetalProfileInput? PreciousMetalProfile,
    Guid IdempotencyId) : IIdempotentCommand<AssetDto>;