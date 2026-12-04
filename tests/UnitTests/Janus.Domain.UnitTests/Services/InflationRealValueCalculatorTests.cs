using Janus.Domain.Models.Core.Services;

namespace Janus.Domain.UnitTests.Services;

public sealed class InflationRealValueCalculatorTests
{
    [Fact]
    public void ToReal_deflates_nominal_by_index_ratio()
    {
        var real = InflationRealValueCalculator.ToReal(200m, indexAsOf: 200m, indexBase: 100m);
        Assert.Equal(100m, real);
    }

    [Fact]
    public void ToReal_returns_null_when_index_missing()
    {
        Assert.Null(InflationRealValueCalculator.ToReal(100m, null, 100m));
    }
}