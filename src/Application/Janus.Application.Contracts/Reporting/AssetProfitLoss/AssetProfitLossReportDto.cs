namespace Janus.Application.Contracts.Reporting.AssetProfitLoss;

public sealed record AssetProfitLossLineDto(
    Guid AssetId,
    string Name,
    string CurrencyCode,
    decimal CostBasis,
    decimal? MarketValue,
    decimal? UnrealizedGainLoss,
    decimal RealizedGainLoss);

public sealed record AssetProfitLossReportDto(
    Guid LedgerId,
    DateOnly AsOfOn,
    IReadOnlyList<AssetProfitLossLineDto> Assets,
    decimal TotalRealizedGainLoss,
    decimal? TotalUnrealizedGainLoss);