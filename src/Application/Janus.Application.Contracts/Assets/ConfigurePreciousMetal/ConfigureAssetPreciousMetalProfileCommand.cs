using Common.Application.Cqrs.Abstractions.Commands;
using Janus.Application.Contracts.Assets;

namespace Janus.Application.Contracts.Assets.ConfigurePreciousMetal;

public sealed record ConfigureAssetPreciousMetalProfileCommand(
    Guid LedgerId,
    Guid AssetId,
    decimal WeightGrams,
    decimal PurityKarat,
    decimal MakingChargeAmount,
    decimal TaxAmount,
    string? CoinDenomination,
    Guid IdempotencyId) : IIdempotentCommand<AssetDto>;