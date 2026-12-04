using Janus.Domain.Models.Core.Services;

namespace Janus.Domain.UnitTests.Services;

public sealed class NetWorthTrendSamplerTests
{
    [Fact]
    public void EnumerateMonthEnds_includes_endpoints_within_range()
    {
        var points = NetWorthTrendSampler.EnumerateMonthEnds(
            new DateOnly(2025, 11, 15),
            new DateOnly(2026, 2, 10));

        Assert.Contains(new DateOnly(2025, 11, 30), points);
        Assert.Contains(new DateOnly(2025, 12, 31), points);
        Assert.Contains(new DateOnly(2026, 1, 31), points);
        Assert.Contains(new DateOnly(2026, 2, 10), points);
    }
}