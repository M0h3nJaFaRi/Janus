using Common.Application.Cqrs.Abstractions.Commands;

namespace Janus.Application.Contracts.Assets.DisposeAsset;

public sealed record DisposeAssetCommand(
    Guid LedgerId,
    Guid AssetId,
    DateOnly DisposedOn,
    decimal Quantity,
    decimal GrossProceeds,
    decimal DisposalFees,
    Guid IdempotencyId) : IIdempotentCommand<AssetDisposalDto>;