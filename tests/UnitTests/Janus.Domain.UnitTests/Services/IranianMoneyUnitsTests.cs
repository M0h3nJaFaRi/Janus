using Janus.Domain.Models.Core.Services;

namespace Janus.Domain.UnitTests.Services;

public sealed class IranianMoneyUnitsTests
{
    [Theory]
    [InlineData(0, 0)]
    [InlineData(10, 1)]
    [InlineData(25, 2.5)]
    public void RialsToTomans_divides_by_ten(decimal rials, decimal expectedTomans)
    {
        Assert.Equal(expectedTomans, IranianMoneyUnits.RialsToTomans(rials));
    }

    [Fact]
    public void TomansToRials_multiplies_by_ten()
    {
        Assert.Equal(50m, IranianMoneyUnits.TomansToRials(5m));
    }
}