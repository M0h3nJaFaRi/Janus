namespace Janus.Domain.Models.Core.Services;

/// <summary>Realized and unrealized P&amp;L snapshot (AST-03 foundation).</summary>
public sealed record AssetProfitLossSnapshot(
    decimal CostBasis,
    decimal? MarketValue,
    decimal? UnrealizedGainLoss,
    decimal RealizedGainLoss);

/// <summary>Computes P&amp;L components for an asset at a point in time.</summary>
public static class AssetProfitLossCalculator
{
    /// <summary>
    /// Builds a snapshot. Realized stays zero until disposals exist; unrealized is null when no market value.
    /// </summary>
    public static AssetProfitLossSnapshot Compute(decimal costBasis, decimal? marketValue, decimal realizedGainLoss = 0m)
    {
        if (costBasis < 0m)
            throw new ArgumentOutOfRangeException(nameof(costBasis));

        decimal? unrealized = marketValue.HasValue ? marketValue.Value - costBasis : null;
        return new AssetProfitLossSnapshot(costBasis, marketValue, unrealized, realizedGainLoss);
    }
}