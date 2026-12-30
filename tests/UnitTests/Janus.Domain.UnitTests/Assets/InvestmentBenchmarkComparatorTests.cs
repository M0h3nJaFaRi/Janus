using Janus.Domain.Models.Core.Services.Assets;

namespace Janus.Domain.UnitTests.Assets;

public sealed class InvestmentBenchmarkComparatorTests
{
    [Fact]
    public void Compare_spread_versus_benchmarks()
    {
        var benchmarks = new[]
        {
            new InvestmentBenchmarkComparator.BenchmarkInput("usd", "USD cash", 5m),
            new InvestmentBenchmarkComparator.BenchmarkInput("gold", "Gold", 8m),
        };

        var result = InvestmentBenchmarkComparator.Compare(0.12m, 2m, benchmarks);
        Assert.Equal(12m, result.PersonalAnnualRatePercent);
        Assert.Equal(2, result.Benchmarks.Count);
        Assert.Equal(7m, result.Benchmarks[0].SpreadVersusPersonalPercent);
    }
}