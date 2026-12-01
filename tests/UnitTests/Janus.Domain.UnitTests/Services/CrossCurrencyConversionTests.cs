using Janus.Domain.Models.Core.Services;
using Janus.Domain.Models.Core.ValueObjects;

namespace Janus.Domain.UnitTests.Services;

public sealed class CrossCurrencyConversionTests
{
    [Fact]
    public void ConvertBaseToQuote_multiplies_by_rate()
    {
        Assert.Equal(84_000m, CrossCurrencyConversion.ConvertBaseToQuote(2m, 42_000m));
    }

    [Fact]
    public void ToFunctionalAmount_converts_quote_line_to_base_ledger()
    {
        var functional = CrossCurrencyConversion.ToFunctionalAmount(
            100m,
            "USD",
            "IRR",
            "USD",
            "IRR",
            42_000m);

        Assert.Equal(4_200_000m, functional);
    }

    [Fact]
    public void Convert_money_preserves_currency_when_same()
    {
        var money = Money.Create(10m, "IRR");
        var result = CrossCurrencyConversion.Convert(money, "IRR", 1m, sourceIsRateBase: true);
        Assert.Equal(money, result);
    }
}