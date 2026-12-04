using Janus.Domain.Models.Core.Aggregate.Assets;
using Xunit;

namespace Janus.Domain.UnitTests.Assets;

public sealed class AssetDepositInterestAccrualIdsTests
{
    [Fact]
    public void Create_is_stable_for_same_asset_and_period_end()
    {
        var assetId = Guid.Parse("018f0000-0000-7000-8000-000000000001");
        var end = new DateOnly(2026, 6, 30);

        var a = AssetDepositInterestAccrualIds.Create(assetId, end);
        var b = AssetDepositInterestAccrualIds.Create(assetId, end);

        Assert.Equal(a, b);
        Assert.NotEqual(AssetDepositInterestAccrualIds.Create(assetId, end.AddMonths(1)), a);
    }
}