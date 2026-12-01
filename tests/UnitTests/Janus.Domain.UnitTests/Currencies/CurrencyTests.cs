using Janus.Domain.Models.Core.Aggregate.Currencies;

namespace Janus.Domain.UnitTests.Currencies;

public sealed class CurrencyTests
{
    private static readonly DateTimeOffset FixedInstant = new(2025, 6, 1, 12, 0, 0, TimeSpan.Zero);

    [Fact]
    public void Create_sets_iso_code_as_id()
    {
        var currency = Currency.Create("irr", "Iranian Rial", decimalPlaces: 0, occurredAtUtc: FixedInstant);

        Assert.Equal("IRR", currency.Id);
        Assert.Equal("Iranian Rial", currency.Name);
        Assert.True(currency.IsActive);
    }

    [Fact]
    public void Create_rejects_decimal_places_above_eight()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            Currency.Create("USD", "US Dollar", decimalPlaces: 9, occurredAtUtc: FixedInstant));
    }
}