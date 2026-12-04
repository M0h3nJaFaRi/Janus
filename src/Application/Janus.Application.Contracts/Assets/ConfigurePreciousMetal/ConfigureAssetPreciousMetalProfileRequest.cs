namespace Janus.Application.Contracts.Assets.ConfigurePreciousMetal;

public sealed record ConfigureAssetPreciousMetalProfileRequest(
    decimal WeightGrams,
    decimal PurityKarat,
    decimal MakingChargeAmount,
    decimal TaxAmount,
    string? CoinDenomination);