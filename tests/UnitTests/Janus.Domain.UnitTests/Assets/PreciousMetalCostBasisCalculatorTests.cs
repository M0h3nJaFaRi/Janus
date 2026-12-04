using Janus.Domain.Models.Core.Aggregate.Assets;
using Janus.Domain.Models.Core.Aggregate.Assets.Enums;
using Janus.Domain.Models.Core.Services;

namespace Janus.Domain.UnitTests.Assets;

public sealed class PreciousMetalCostBasisCalculatorTests
{
    [Fact]
    public void Fine_weight_scales_by_karat_over_24()
    {
        var asset = CreateGoldAsset(quantity: 10m);
        var fine = PreciousMetalCostBasisCalculator.FineWeightGrams(asset.Lots, purityKarat: 18m);
        Assert.Equal(7.5m, fine);
    }

    [Fact]
    public void Total_cost_includes_prorated_making_charge_and_tax()
    {
        var asset = CreateGoldAsset(quantity: 10m, unitCost: 100m);
        asset.ConfigurePreciousMetalProfile(10m, 24m, makingChargeAmount: 1000m, taxAmount: 500m, coinDenomination: null);

        var total = PreciousMetalCostBasisCalculator.TotalCostBasis(asset.Lots, asset.PreciousMetalProfile);
        Assert.Equal(2500m, total);
    }

    private static Asset CreateGoldAsset(decimal quantity, decimal unitCost = 1m) =>
        Asset.CreateWithInitialLot(
            Guid.NewGuid(),
            Guid.NewGuid(),
            "Gold",
            AssetKind.Gold,
            1,
            "IRR",
            quantity,
            unitCost,
            0m,
            new DateOnly(2025, 1, 1));
}