using Janus.Domain.Models.Core.Aggregate.Assets.Entities;

namespace Janus.Domain.Models.Core.Services;

/// <summary>Remaining acquisition cost from open lots (ADR 0012).</summary>
public static class AssetCostBasisCalculator
{
    /// <summary>Sums remaining cost basis across lots.</summary>
    public static decimal RemainingCostBasis(IEnumerable<AssetLot> lots)
    {
        ArgumentNullException.ThrowIfNull(lots);
        return lots.Where(l => l.RemainingQuantity > 0m).Sum(l => l.RemainingCostBasis());
    }
}