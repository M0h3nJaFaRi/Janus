using Common.Application.Cqrs.Abstractions.Commands;
using Janus.Application.Contracts.Assets;

namespace Janus.Application.Contracts.Assets.RecordValuation;

public sealed record RecordAssetValuationCommand(
    Guid LedgerId,
    Guid AssetId,
    DateOnly EffectiveOn,
    decimal MarketValue,
    string? Memo,
    Guid IdempotencyId) : IIdempotentCommand<AssetDto>;