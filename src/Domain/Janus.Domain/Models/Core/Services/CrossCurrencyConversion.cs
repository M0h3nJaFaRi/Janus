using Janus.Domain.Models.Core.ValueObjects;

namespace Janus.Domain.Models.Core.Services;

/// <summary>
/// Pure FX math for LED-07 (ADR 0003, ADR 0008). Rates mean: 1 base = rate quote.
/// </summary>
public static class CrossCurrencyConversion
{
    /// <summary>
    /// Converts an amount in base currency to quote currency using the stored rate orientation.
    /// </summary>
    public static decimal ConvertBaseToQuote(decimal baseAmount, decimal rate)
    {
        if (rate <= 0m)
            throw new ArgumentOutOfRangeException(nameof(rate), "Exchange rate must be positive.");

        return baseAmount * rate;
    }

    /// <summary>
    /// Converts an amount in quote currency to base currency using the stored rate orientation.
    /// </summary>
    public static decimal ConvertQuoteToBase(decimal quoteAmount, decimal rate)
    {
        if (rate <= 0m)
            throw new ArgumentOutOfRangeException(nameof(rate), "Exchange rate must be positive.");

        return quoteAmount / rate;
    }

    /// <summary>
    /// Expresses a money amount in the ledger functional (base) currency.
    /// </summary>
    /// <param name="amount">Signed amount in <paramref name="amountCurrencyCode"/>.</param>
    /// <param name="amountCurrencyCode">Line currency.</param>
    /// <param name="ledgerBaseCurrencyCode">Ledger base ISO code.</param>
    /// <param name="rateBaseCurrencyCode">Base side of the selected FX row.</param>
    /// <param name="rateQuoteCurrencyCode">Quote side of the selected FX row.</param>
    /// <param name="rate">1 base = rate quote.</param>
    public static decimal ToFunctionalAmount(
        decimal amount,
        string amountCurrencyCode,
        string ledgerBaseCurrencyCode,
        string rateBaseCurrencyCode,
        string rateQuoteCurrencyCode,
        decimal rate)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(amountCurrencyCode);
        ArgumentException.ThrowIfNullOrWhiteSpace(ledgerBaseCurrencyCode);

        var line = CurrencyCode.Create(amountCurrencyCode).Value;
        var ledgerBase = CurrencyCode.Create(ledgerBaseCurrencyCode).Value;

        if (line == ledgerBase)
            return amount;

        var rateBase = CurrencyCode.Create(rateBaseCurrencyCode).Value;
        var rateQuote = CurrencyCode.Create(rateQuoteCurrencyCode).Value;

        if (line == rateBase && ledgerBase == rateQuote)
            return ConvertBaseToQuote(amount, rate);

        if (line == rateQuote && ledgerBase == rateBase)
            return ConvertQuoteToBase(amount, rate);

        throw new ArgumentException(
            $"Cannot convert {line} to ledger base {ledgerBase} with pair {rateBase}/{rateQuote}.",
            nameof(amountCurrencyCode));
    }

    /// <summary>
    /// Converts a <see cref="Money"/> value into another currency using direct pair orientation.
    /// </summary>
    public static Money Convert(Money source, string targetCurrencyCode, decimal rate, bool sourceIsRateBase)
    {
        ArgumentNullException.ThrowIfNull(source);
        var target = CurrencyCode.Create(targetCurrencyCode);

        if (source.Currency == target)
            return source;

        var converted = sourceIsRateBase
            ? ConvertBaseToQuote(source.Amount, rate)
            : ConvertQuoteToBase(source.Amount, rate);

        return Money.Create(converted, target);
    }
}