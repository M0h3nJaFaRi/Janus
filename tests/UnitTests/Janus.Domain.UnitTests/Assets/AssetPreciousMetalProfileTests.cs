using Janus.Domain.Models.Core.Aggregate.Assets;
using Janus.Domain.Models.Core.Aggregate.Assets.Enums;

namespace Janus.Domain.UnitTests.Assets;

public sealed class AssetPreciousMetalProfileTests
{
    [Fact]
    public void Configure_precious_metal_requires_gold_or_coin_kind()
    {
        var asset = Asset.CreateWithInitialLot(
            Guid.NewGuid(),
            Guid.NewGuid(),
            "Cash",
            AssetKind.Generic,
            1,
            "IRR",
            1m,
            1m,
            0m,
            new DateOnly(2025, 1, 1));

        Assert.Throws<InvalidOperationException>(() =>
            asset.ConfigurePreciousMetalProfile(1m, 22m, 0m, 0m, null));
    }

    [Fact]
    public void Coin_requires_denomination()
    {
        var asset = Asset.CreateWithInitialLot(
            Guid.NewGuid(),
            Guid.NewGuid(),
            "Coin",
            AssetKind.Coin,
            1,
            "IRR",
            8.13m,
            50_000_000m,
            0m,
            new DateOnly(2025, 1, 1));

        Assert.Throws<ArgumentException>(() =>
            asset.ConfigurePreciousMetalProfile(8.13m, 22m, 100m, 50m, null));

        var profile = asset.ConfigurePreciousMetalProfile(8.13m, 22m, 100m, 50m, "Azadi");
        Assert.Equal("Azadi", profile.CoinDenomination);
    }
}