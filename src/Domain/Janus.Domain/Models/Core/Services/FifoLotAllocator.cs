using Janus.Domain.Models.Core.Aggregate.Assets.Entities;

namespace Janus.Domain.Models.Core.Services;

/// <summary>One FIFO slice against an open lot (ADR 0012).</summary>
public sealed record FifoAllocationSlice(
    AssetLot Lot,
    decimal Quantity,
    decimal AllocatedCostBasis,
    decimal AllocatedProceeds,
    decimal RealizedGainLoss);

/// <summary>Allocates disposal quantity to lots in FIFO order without mutating lots.</summary>
public static class FifoLotAllocator
{
    /// <summary>
    /// Builds FIFO slices. <paramref name="netProceeds"/> is allocated by disposed quantity ratio;
    /// the final slice absorbs rounding remainder so proceeds sum to net exactly.
    /// Cost basis uses original lot quantity for fee pro-rata.
    /// </summary>
    public static IReadOnlyList<FifoAllocationSlice> Allocate(
        IEnumerable<AssetLot> lots,
        decimal quantityToDispose,
        decimal netProceeds)
    {
        ArgumentNullException.ThrowIfNull(lots);

        if (quantityToDispose <= 0m)
            throw new ArgumentOutOfRangeException(nameof(quantityToDispose));

        if (netProceeds < 0m)
            throw new ArgumentOutOfRangeException(nameof(netProceeds));

        var openLots = lots
            .Where(l => l.RemainingQuantity > 0m)
            .OrderBy(l => l.AcquiredOn)
            .ThenBy(l => l.SequenceNumber)
            .ToArray();

        var totalOpen = openLots.Sum(l => l.RemainingQuantity);
        if (quantityToDispose > totalOpen)
            throw new InvalidOperationException("Disposal quantity exceeds open lot balance.");

        var drafts = new List<(AssetLot Lot, decimal Quantity, decimal AllocatedCost)>();
        var remaining = quantityToDispose;

        foreach (var lot in openLots)
        {
            if (remaining <= 0m)
                break;

            var take = Math.Min(lot.RemainingQuantity, remaining);
            var costRatio = take / lot.Quantity;
            var allocatedCost = lot.TotalAcquisitionCost() * costRatio;
            drafts.Add((lot, take, allocatedCost));
            remaining -= take;
        }

        var slices = new List<FifoAllocationSlice>(drafts.Count);
        var proceedsAssigned = 0m;

        for (var i = 0; i < drafts.Count; i++)
        {
            var (lot, take, allocatedCost) = drafts[i];
            var proceedsShare = i == drafts.Count - 1
                ? netProceeds - proceedsAssigned
                : Math.Round(netProceeds * (take / quantityToDispose), 8, MidpointRounding.AwayFromZero);

            if (i < drafts.Count - 1)
                proceedsAssigned += proceedsShare;

            slices.Add(new FifoAllocationSlice(lot, take, allocatedCost, proceedsShare, proceedsShare - allocatedCost));
        }

        return slices;
    }
}