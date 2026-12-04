using Janus.Domain.Models.Core.Aggregate.Assets.Entities;

namespace Janus.Domain.Models.Core.Services;

/// <summary>Extends lot cost basis with ojrat and tax for gold/coin (AST-09).</summary>
public static class PreciousMetalCostBasisCalculator
{
    /// <summary>Fine gold weight from remaining lot quantity and karat purity.</summary>
    public static decimal FineWeightGrams(IEnumerable<AssetLot> lots, decimal purityKarat)
    {
        ArgumentNullException.ThrowIfNull(lots);
        if (purityKarat <= 0m || purityKarat > 24m)
            throw new ArgumentOutOfRangeException(nameof(purityKarat));

        var remaining = lots.Where(l => l.RemainingQuantity > 0m).Sum(l => l.RemainingQuantity);
        return remaining * (purityKarat / 24m);
    }

    /// <summary>
    /// Lot remaining cost plus prorated making charge and tax by remaining weight /
    /// profile reference weight.
    /// </summary>
    public static decimal TotalCostBasis(IEnumerable<AssetLot> lots, AssetPreciousMetalProfile? profile)
    {
        var lotBasis = AssetCostBasisCalculator.RemainingCostBasis(lots);
        if (profile is null)
            return lotBasis;

        var remainingWeight = lots.Where(l => l.RemainingQuantity > 0m).Sum(l => l.RemainingQuantity);
        if (remainingWeight <= 0m)
            return lotBasis;

        var ratio = profile.WeightGrams <= 0m
            ? 0m
            : Math.Min(1m, remainingWeight / profile.WeightGrams);

        return lotBasis
            + profile.MakingChargeAmount * ratio
            + profile.TaxAmount * ratio;
    }
}