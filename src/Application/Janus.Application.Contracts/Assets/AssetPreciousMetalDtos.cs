namespace Janus.Application.Contracts.Assets;

public sealed record AssetPreciousMetalProfileInput(
    decimal WeightGrams,
    decimal PurityKarat,
    decimal MakingChargeAmount,
    decimal TaxAmount,
    string? CoinDenomination);

public sealed record AssetPreciousMetalProfileDto(
    Guid Id,
    decimal WeightGrams,
    decimal PurityKarat,
    decimal MakingChargeAmount,
    decimal TaxAmount,
    string? CoinDenomination,
    decimal FineWeightGrams);