using Janus.Domain.Models.Core.Aggregate.ExchangeRates;

namespace Janus.Domain.Models.Core.Services;

/// <summary>
/// Picks the applicable FX row at posting time (ADR 0003).
/// </summary>
public static class ExchangeRateSelection
{
    /// <summary>
    /// Result of rate lookup including stored orientation.
    /// </summary>
    /// <param name="BaseCurrencyCode">Base side (1 base = rate quote).</param>
    /// <param name="QuoteCurrencyCode">Quote side.</param>
    /// <param name="Rate">Positive rate value.</param>
    /// <param name="EffectiveAtUtc">UTC instant from which the rate applies.</param>
    /// <param name="LedgerScoped">True when the row belongs to the ledger, not global.</param>
    public sealed record SelectedExchangeRate(
        string BaseCurrencyCode,
        string QuoteCurrencyCode,
        decimal Rate,
        DateTimeOffset EffectiveAtUtc,
        bool LedgerScoped);

    /// <summary>
    /// Selects the nearest rate with <c>effective_at &lt;= postingTime</c>, preferring ledger overrides.
    /// </summary>
    public static SelectedExchangeRate? SelectForPosting(
        IEnumerable<ExchangeRate> candidates,
        string fromCurrencyCode,
        string toCurrencyCode,
        DateTimeOffset postingTimeUtc,
        Guid? ledgerId = null)
    {
        ArgumentNullException.ThrowIfNull(candidates);
        ArgumentException.ThrowIfNullOrWhiteSpace(fromCurrencyCode);
        ArgumentException.ThrowIfNullOrWhiteSpace(toCurrencyCode);

        var from = fromCurrencyCode.Trim().ToUpperInvariant();
        var to = toCurrencyCode.Trim().ToUpperInvariant();
        if (from == to)
            return null;

        var active = candidates.Where(r => !r.IsDeleted && r.EffectiveAtUtc <= postingTimeUtc).ToList();
        if (active.Count == 0)
            return null;

        var direct = active
            .Where(r => r.BaseCurrencyCode == from && r.QuoteCurrencyCode == to)
            .OrderByDescending(r => r.LedgerId == ledgerId)
            .ThenByDescending(r => r.LedgerId.HasValue)
            .ThenByDescending(r => r.EffectiveAtUtc)
            .FirstOrDefault();

        if (direct is not null)
        {
            return new SelectedExchangeRate(
                direct.BaseCurrencyCode,
                direct.QuoteCurrencyCode,
                direct.Rate,
                direct.EffectiveAtUtc,
                direct.LedgerId == ledgerId);
        }

        var inverse = active
            .Where(r => r.BaseCurrencyCode == to && r.QuoteCurrencyCode == from)
            .OrderByDescending(r => r.LedgerId == ledgerId)
            .ThenByDescending(r => r.LedgerId.HasValue)
            .ThenByDescending(r => r.EffectiveAtUtc)
            .FirstOrDefault();

        return inverse is null
            ? null
            : new SelectedExchangeRate(
                inverse.BaseCurrencyCode,
                inverse.QuoteCurrencyCode,
                inverse.Rate,
                inverse.EffectiveAtUtc,
                inverse.LedgerId == ledgerId);
    }
}