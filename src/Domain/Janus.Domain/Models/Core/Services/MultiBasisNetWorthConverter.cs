using Janus.Domain.Models.Core.Aggregate.ExchangeRates;
using Janus.Domain.Models.Core.Aggregate.MarketQuotes;
using Janus.Domain.Models.Core.Aggregate.MarketQuotes.Enums;

namespace Janus.Domain.Models.Core.Services;

/// <summary>Expresses functional net worth in IRR, USD, and gold grams (AST-08).</summary>
public static class MultiBasisNetWorthConverter
{
    public const string IrrCurrency = "IRR";
    public const string UsdCurrency = "USD";

    /// <summary>One basis conversion result.</summary>
    public sealed record BasisAmount(string Unit, decimal? Amount, string? UnavailableReason);

    /// <summary>Multi-basis snapshot.</summary>
    public sealed record Snapshot(BasisAmount Irr, BasisAmount Usd, BasisAmount GoldGram);

    /// <summary>
    /// Converts functional net worth using historical FX (UTC effective) and civil-date gold quotes with carry-forward.
    /// </summary>
    public static Snapshot Convert(
        decimal netWorthFunctional,
        string functionalCurrencyCode,
        DateOnly asOfOn,
        Guid? ledgerId,
        IReadOnlyList<ExchangeRate> exchangeRates,
        IReadOnlyList<CommodityQuote> goldQuotes)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(functionalCurrencyCode);

        var asOfUtc = AsOfCivilDate.EndOfDayUtc(asOfOn);
        var functional = functionalCurrencyCode.Trim().ToUpperInvariant();

        var irr = ToCurrency(
            netWorthFunctional,
            functional,
            IrrCurrency,
            asOfUtc,
            ledgerId,
            exchangeRates);

        var usd = ToCurrency(
            netWorthFunctional,
            functional,
            UsdCurrency,
            asOfUtc,
            ledgerId,
            exchangeRates);

        var gold = ToGoldGrams(netWorthFunctional, functional, asOfOn, ledgerId, exchangeRates, goldQuotes);

        return new Snapshot(irr, usd, gold);
    }

    private static BasisAmount ToCurrency(
        decimal amountFunctional,
        string functionalCurrency,
        string targetCurrency,
        DateTimeOffset asOfUtc,
        Guid? ledgerId,
        IReadOnlyList<ExchangeRate> exchangeRates)
    {
        if (functionalCurrency == targetCurrency)
            return new BasisAmount(targetCurrency, amountFunctional, null);

        var selected = ExchangeRateSelection.SelectForPosting(
            exchangeRates,
            functionalCurrency,
            targetCurrency,
            asOfUtc,
            ledgerId);

        if (selected is null)
            return new BasisAmount(targetCurrency, null, $"No exchange rate for {functionalCurrency}/{targetCurrency} on or before as-of.");

        var converted = CrossCurrencyConversion.ToFunctionalAmount(
            amountFunctional,
            functionalCurrency,
            targetCurrency,
            selected.BaseCurrencyCode,
            selected.QuoteCurrencyCode,
            selected.Rate);

        return new BasisAmount(targetCurrency, converted, null);
    }

    private static BasisAmount ToGoldGrams(
        decimal amountFunctional,
        string functionalCurrency,
        DateOnly asOfOn,
        Guid? ledgerId,
        IReadOnlyList<ExchangeRate> exchangeRates,
        IReadOnlyList<CommodityQuote> goldQuotes)
    {
        var asOfUtc = AsOfCivilDate.EndOfDayUtc(asOfOn);

        decimal irrAmount;
        if (functionalCurrency == IrrCurrency)
        {
            irrAmount = amountFunctional;
        }
        else
        {
            var toIrr = ExchangeRateSelection.SelectForPosting(
                exchangeRates,
                functionalCurrency,
                IrrCurrency,
                asOfUtc,
                ledgerId);

            if (toIrr is null)
                return new BasisAmount("XAU_G", null, $"No exchange rate for {functionalCurrency}/{IrrCurrency} on or before as-of.");

            irrAmount = CrossCurrencyConversion.ToFunctionalAmount(
                amountFunctional,
                functionalCurrency,
                IrrCurrency,
                toIrr.BaseCurrencyCode,
                toIrr.QuoteCurrencyCode,
                toIrr.Rate);
        }

        var quote = SelectGoldQuote(goldQuotes, asOfOn, ledgerId);
        if (quote is null)
            return new BasisAmount("XAU_G", null, "No gold gram price on or before as-of (carry-forward).");

        if (quote.PricePerGramInQuoteCurrency <= 0m)
            return new BasisAmount("XAU_G", null, "Gold quote must be positive.");

        var grams = irrAmount / quote.PricePerGramInQuoteCurrency;
        return new BasisAmount("XAU_G", grams, null);
    }

    private static CommodityQuote? SelectGoldQuote(
        IReadOnlyList<CommodityQuote> goldQuotes,
        DateOnly asOfOn,
        Guid? ledgerId)
    {
        var active = goldQuotes
            .Where(q => !q.IsDeleted && q.Kind == CommodityKind.GoldGram)
            .Where(q => q.LedgerId is null || q.LedgerId == ledgerId)
            .ToList();

        CommodityQuote? ledger = DatedQuoteSelection.SelectAsOf(
            active.Where(q => q.LedgerId == ledgerId),
            asOfOn,
            q => q.EffectiveOn,
            q => q.CreatedAt);

        if (ledger is not null)
            return ledger;

        return DatedQuoteSelection.SelectAsOf(
            active.Where(q => q.LedgerId is null),
            asOfOn,
            q => q.EffectiveOn,
            q => q.CreatedAt);
    }
}