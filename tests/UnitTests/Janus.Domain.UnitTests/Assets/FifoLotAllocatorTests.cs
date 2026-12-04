using Janus.Domain.Models.Core.Aggregate.Assets;
using Janus.Domain.Models.Core.Aggregate.Assets.Enums;
using Janus.Domain.Models.Core.Services;
using Xunit;

namespace Janus.Domain.UnitTests.Assets;

public sealed class FifoLotAllocatorTests
{
    private static Asset CreateFund(params (DateOnly acquired, decimal qty, decimal unit, decimal fees)[] lots)
    {
        var ledgerId = Guid.CreateVersion7();
        var asset = Asset.CreateWithInitialLot(
            Guid.CreateVersion7(),
            ledgerId,
            "ETF",
            AssetKind.Investment,
            1,
            "IRR",
            lots[0].qty,
            lots[0].unit,
            lots[0].fees,
            lots[0].acquired);

        for (var i = 1; i < lots.Length; i++)
            asset.AddLot(lots[i].qty, lots[i].unit, lots[i].fees, lots[i].acquired);

        return asset;
    }

    [Fact]
    public void Partial_disposal_with_fees_allocates_cost_including_fee_pro_rata()
    {
        var asset = Asset.CreateWithInitialLot(
            Guid.CreateVersion7(),
            Guid.CreateVersion7(),
            "Fund",
            AssetKind.Investment,
            1,
            "IRR",
            quantity: 10m,
            unitCost: 100m,
            acquisitionFees: 50m,
            acquiredOn: new DateOnly(2026, 1, 1));

        var slices = FifoLotAllocator.Allocate(asset.Lots, quantityToDispose: 5m, netProceeds: 600m);
        var slice = Assert.Single(slices);

        Assert.Equal(5m, slice.Quantity);
        Assert.Equal(525m, slice.AllocatedCostBasis);
        Assert.Equal(600m, slice.AllocatedProceeds);
        Assert.Equal(75m, slice.RealizedGainLoss);
    }

    [Fact]
    public void Two_lot_fifo_consumes_older_lot_first()
    {
        var asset = CreateFund(
            (new DateOnly(2026, 1, 1), 10m, 100m, 0m),
            (new DateOnly(2026, 2, 1), 10m, 120m, 0m));

        var slices = FifoLotAllocator.Allocate(asset.Lots, 8m, 880m);
        var slice = Assert.Single(slices);

        Assert.Equal(asset.Lots.OrderBy(l => l.SequenceNumber).First().Id, slice.Lot.Id);
        Assert.Equal(8m, slice.Quantity);
        Assert.Equal(800m, slice.AllocatedCostBasis);
        Assert.Equal(880m, slice.AllocatedProceeds);
        Assert.Equal(80m, slice.RealizedGainLoss);
    }

    [Fact]
    public void Disposal_spanning_two_lots_splits_proceeds_by_quantity()
    {
        var asset = CreateFund(
            (new DateOnly(2026, 1, 1), 10m, 100m, 0m),
            (new DateOnly(2026, 2, 1), 10m, 120m, 0m));

        var slices = FifoLotAllocator.Allocate(asset.Lots, 15m, netProceeds: 1650m).ToArray();
        Assert.Equal(2, slices.Length);

        var first = slices[0];
        var second = slices[1];

        Assert.Equal(10m, first.Quantity);
        Assert.Equal(1000m, first.AllocatedCostBasis);
        Assert.Equal(1100m, first.AllocatedProceeds);
        Assert.Equal(100m, first.RealizedGainLoss);

        Assert.Equal(5m, second.Quantity);
        Assert.Equal(600m, second.AllocatedCostBasis);
        Assert.Equal(550m, second.AllocatedProceeds);
        Assert.Equal(-50m, second.RealizedGainLoss);
    }

    [Fact]
    public void Disposal_fees_reduce_net_proceeds_before_slice_allocation()
    {
        var asset = Asset.CreateWithInitialLot(
            Guid.CreateVersion7(),
            Guid.CreateVersion7(),
            "Fund",
            AssetKind.Investment,
            1,
            "IRR",
            10m,
            100m,
            0m,
            new DateOnly(2026, 1, 1));

        var disposal = asset.RecordDisposal(
            new DateOnly(2026, 6, 1),
            quantity: 10m,
            grossProceeds: 1100m,
            disposalFees: 100m);

        Assert.Equal(1000m, disposal.NetProceeds());
        Assert.Equal(0m, disposal.TotalRealizedGainLoss);
        Assert.Equal(0m, asset.Lots.Single().RemainingQuantity);
    }

    [Fact]
    public void Oversell_throws()
    {
        var asset = CreateFund((new DateOnly(2026, 1, 1), 5m, 100m, 0m));
        Assert.Throws<InvalidOperationException>(() => FifoLotAllocator.Allocate(asset.Lots, 6m, 600m));
    }
}