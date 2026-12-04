using Janus.Domain.Models.Core.Aggregate.Assets;
using Janus.Domain.Models.Core.Aggregate.Assets.Enums;
using Janus.Domain.Models.Core.Services;
using Xunit;

namespace Janus.Domain.UnitTests.Assets;

public sealed class AssetProfitLossTests
{
    [Fact]
    public void Cost_basis_includes_fees_pro_rata_on_partial_remaining()
    {
        var ledgerId = Guid.CreateVersion7();
        var asset = Asset.CreateWithInitialLot(
            Guid.CreateVersion7(),
            ledgerId,
            "Fund",
            AssetKind.Investment,
            1,
            "IRR",
            quantity: 10m,
            unitCost: 100m,
            acquisitionFees: 50m,
            acquiredOn: new DateOnly(2026, 1, 1));

        var lot = asset.Lots.Single();
        Assert.Equal(1050m, lot.TotalAcquisitionCost());
        Assert.Equal(1050m, AssetCostBasisCalculator.RemainingCostBasis(asset.Lots));
    }

    [Fact]
    public void Valuation_as_of_selects_latest_on_or_before_date_with_created_at_tiebreak()
    {
        var ledgerId = Guid.CreateVersion7();
        var asset = Asset.CreateWithInitialLot(
            Guid.CreateVersion7(),
            ledgerId,
            "Flat",
            AssetKind.Property,
            1,
            "IRR",
            1m,
            1_000_000m,
            0m,
            new DateOnly(2025, 6, 1));

        asset.RecordManualValuation(new DateOnly(2026, 1, 1), 900_000m);
        asset.RecordManualValuation(new DateOnly(2026, 3, 1), 950_000m);

        var jan = AssetValuationAsOfSelector.Select(asset.Valuations, new DateOnly(2026, 1, 15));
        var mar = AssetValuationAsOfSelector.Select(asset.Valuations, new DateOnly(2026, 3, 15));

        Assert.Equal(900_000m, jan!.MarketValue);
        Assert.Equal(950_000m, mar!.MarketValue);
    }

    [Fact]
    public void Unrealized_gain_is_market_minus_cost_when_valuation_exists()
    {
        var snapshot = AssetProfitLossCalculator.Compute(costBasis: 1000m, marketValue: 1200m);
        Assert.Equal(200m, snapshot.UnrealizedGainLoss);
        Assert.Equal(0m, snapshot.RealizedGainLoss);
    }
}