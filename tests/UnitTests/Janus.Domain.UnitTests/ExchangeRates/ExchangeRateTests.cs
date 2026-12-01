using Janus.Domain.Models.Core.Aggregate.ExchangeRates;
using Janus.Domain.Models.Core.Aggregate.ExchangeRates.Enums;

namespace Janus.Domain.UnitTests.ExchangeRates;

public sealed class ExchangeRateTests
{
    private static readonly DateTimeOffset FixedInstant = new(2025, 6, 1, 12, 0, 0, TimeSpan.Zero);

    [Fact]
    public void Create_normalizes_currency_codes()
    {
        var rate = ExchangeRate.Create(
            Guid.NewGuid(),
            "usd",
            "irr",
            42_000m,
            FixedInstant,
            ExchangeRateSource.Manual,
            occurredAtUtc: FixedInstant);

        Assert.Equal("USD", rate.BaseCurrencyCode);
        Assert.Equal("IRR", rate.QuoteCurrencyCode);
        Assert.Equal(42_000m, rate.Rate);
    }

    [Fact]
    public void Create_rejects_identical_pair()
    {
        Assert.Throws<ArgumentException>(() =>
            ExchangeRate.Create(Guid.NewGuid(), "USD", "USD", 1m, FixedInstant, occurredAtUtc: FixedInstant));
    }
}