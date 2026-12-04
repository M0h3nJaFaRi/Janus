using Janus.Domain.Models.Core.Aggregate.ExchangeRates;
using Janus.Domain.Models.Core.Services;

namespace Janus.Application.Obligations;

/// <summary>Converts obligation and recurring amounts into ledger functional currency at forecast time.</summary>
internal sealed class ForecastFunctionalConverter
{
    private readonly string _ledgerBaseCurrency;
    private readonly Guid _ledgerId;
    private readonly DateTimeOffset _asOfUtc;
    private readonly IReadOnlyList<ExchangeRate> _rates;

    public ForecastFunctionalConverter(
        string ledgerBaseCurrency,
        Guid ledgerId,
        DateTimeOffset asOfUtc,
        IReadOnlyList<ExchangeRate> rates)
    {
        _ledgerBaseCurrency = ledgerBaseCurrency.Trim().ToUpperInvariant();
        _ledgerId = ledgerId;
        _asOfUtc = asOfUtc;
        _rates = rates;
    }

    public decimal ToFunctional(decimal amount, string currencyCode)
    {
        var code = currencyCode.Trim().ToUpperInvariant();
        if (code == _ledgerBaseCurrency)
            return amount;

        var selected = ExchangeRateSelection.SelectForPosting(_rates, code, _ledgerBaseCurrency, _asOfUtc, _ledgerId)
            ?? throw new InvalidOperationException($"No exchange rate for {code} to {_ledgerBaseCurrency} at forecast time.");

        return CrossCurrencyConversion.ToFunctionalAmount(
            amount,
            code,
            _ledgerBaseCurrency,
            selected.BaseCurrencyCode,
            selected.QuoteCurrencyCode,
            selected.Rate);
    }
}