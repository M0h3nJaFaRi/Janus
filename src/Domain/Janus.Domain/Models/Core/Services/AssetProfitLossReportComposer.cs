using Janus.Domain.Models.Core.Aggregate.Assets;

namespace Janus.Domain.Models.Core.Services;

/// <summary>Per-asset P&amp;L row (RPT-05).</summary>
public sealed record AssetProfitLossReportLine(
    Guid AssetId,
    string Name,
    string CurrencyCode,
  decimal CostBasis,
    decimal? MarketValue,
    decimal? UnrealizedGainLoss,
    decimal RealizedGainLoss);

/// <summary>Builds asset P&amp;L report lines at a civil date (RPT-05).</summary>
public static class AssetProfitLossReportComposer
{
    public static IReadOnlyList<AssetProfitLossReportLine> Compose(
        IReadOnlyList<Asset> assets,
        DateOnly asOfOn)
    {
        ArgumentNullException.ThrowIfNull(assets);

        var lines = new List<AssetProfitLossReportLine>(assets.Count);
        foreach (var asset in assets.OrderBy(a => a.Name, StringComparer.OrdinalIgnoreCase))
        {
            var cost = AssetCostBasisCalculator.RemainingCostBasis(asset.Lots);
            var valuation = AssetValuationAsOfSelector.Select(asset.Valuations, asOfOn);
            var market = valuation?.MarketValue;
            var realized = asset.TotalRealizedGainLoss();
            var pl = AssetProfitLossCalculator.Compute(cost, market, realized);

            lines.Add(new AssetProfitLossReportLine(
                asset.Id,
                asset.Name,
                asset.CurrencyCode,
                pl.CostBasis,
                pl.MarketValue,
                pl.UnrealizedGainLoss,
                pl.RealizedGainLoss));
        }

        return lines;
    }
}