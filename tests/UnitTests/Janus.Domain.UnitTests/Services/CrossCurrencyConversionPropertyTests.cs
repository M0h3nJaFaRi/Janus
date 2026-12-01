using FsCheck;
using FsCheck.Xunit;
using Janus.Domain.Models.Core.Services;

namespace Janus.Domain.UnitTests.Services;

public sealed class CrossCurrencyConversionPropertyTests
{
    [Property(MaxTest = 200)]
    public Property Base_quote_round_trip_is_identity()
    {
        return Prop.ForAll(PositiveRate(), rate =>
        {
            const decimal amount = 123.456m;
            var quote = CrossCurrencyConversion.ConvertBaseToQuote(amount, rate);
            var roundTrip = CrossCurrencyConversion.ConvertQuoteToBase(quote, rate);
            return roundTrip == amount;
        });
    }

    private static Arbitrary<decimal> PositiveRate() =>
        Arb.From(
            from mantissa in Gen.Choose(1, 9_999_999)
            from scale in Gen.Choose(-2, 4)
            let rate = mantissa * (decimal)Math.Pow(10, scale)
            where rate > 0m && rate < 1_000_000_000m
            select rate);
}