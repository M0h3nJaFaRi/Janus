using Janus.Domain.Models.Core.Aggregate.ExchangeRates;
using Janus.Domain.Models.Core.Aggregate.MarketQuotes;
using Janus.Domain.Models.Core.Aggregate.MarketQuotes.Enums;
using Janus.Domain.Models.Core.Services;

namespace Janus.Domain.UnitTests.Assets;

public sealed class MultiBasisNetWorthConverterTests
{
    private static readonly DateTimeOffset T0 = new(2025, 1, 1, 0, 0, 0, TimeSpan.Zero);

    [Fact]
    public void Convert_uses_carry_forward_gold_quote_and_fx()
    {
        var asOf = new DateOnly(2025, 2, 1);
        var rates = new List<ExchangeRate>
        {
            ExchangeRate.Create(Guid.NewGuid(), "USD", "IRR", 50_000m, T0, occurredAtUtc: T0),
        };
        var gold = new List<CommodityQuote>
        {
            CommodityQuote.Create(
                Guid.NewGuid(),
                CommodityKind.GoldGram,
                "IRR",
                5_000_000m,
                new DateOnly(2025, 1, 1)),
        };

        var snapshot = MultiBasisNetWorthConverter.Convert(
            netWorthFunctional: 100m,
            functionalCurrencyCode: "USD",
            asOfOn: asOf,
            ledgerId: null,
            exchangeRates: rates,
            goldQuotes: gold);

        Assert.Equal(100m, snapshot.Usd.Amount);
        Assert.Equal(5_000_000m, snapshot.Irr.Amount);
        Assert.Equal(1m, snapshot.GoldGram.Amount);
    }

    [Fact]
    public void Convert_prefers_ledger_gold_override()
    {
        var ledgerId = Guid.NewGuid();
        var asOf = new DateOnly(2025, 2, 1);
        var gold = new List<CommodityQuote>
        {
            CommodityQuote.Create(Guid.NewGuid(), CommodityKind.GoldGram, "IRR", 4_000_000m, new DateOnly(2025, 1, 1)),
            CommodityQuote.Create(
                Guid.NewGuid(),
                CommodityKind.GoldGram,
                "IRR",
                5_000_000m,
                new DateOnly(2025, 1, 1),
                ledgerId: ledgerId),
        };

        var snapshot = MultiBasisNetWorthConverter.Convert(
            5_000_000m,
            "IRR",
            asOf,
            ledgerId,
            [],
            gold);

        Assert.Equal(1m, snapshot.GoldGram.Amount);
    }
}