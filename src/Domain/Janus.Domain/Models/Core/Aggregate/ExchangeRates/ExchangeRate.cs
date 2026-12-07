using Common.Domain.Core;
using Common.Domain.Events;
using Janus.Domain.Models.Core.Aggregate.ExchangeRates.Enums;
using Janus.Domain.Models.Core.Aggregate.ExchangeRates.Events;
using Janus.Domain.Models.Core.ValueObjects;

namespace Janus.Domain.Models.Core.Aggregate.ExchangeRates;

/// <summary>
/// Historical FX quote (LED-07). Ledger override when <see cref="LedgerId"/> is set; otherwise system-wide.
/// Rate semantics: 1 <see cref="BaseCurrencyCode"/> = <see cref="Rate"/> <see cref="QuoteCurrencyCode"/>.
/// </summary>
public sealed class ExchangeRate : AggregateRoot<Guid>
{
    /// <summary>
    /// Optional ledger scope; null means global rate.
    /// </summary>
    public Guid? LedgerId { get; private set; }

    /// <summary>
    /// Base side of the pair (numerator currency in ADR 0003).
    /// </summary>
    public string BaseCurrencyCode { get; private set; }

    /// <summary>
    /// Quote side of the pair.
    /// </summary>
    public string QuoteCurrencyCode { get; private set; }

    /// <summary>
    /// Units of quote per one unit of base.
    /// </summary>
    public decimal Rate { get; private set; }

    /// <summary>
    /// UTC instant from which this rate may be used (inclusive).
    /// </summary>
    public DateTimeOffset EffectiveAtUtc { get; private set; }

    /// <summary>
    /// Provenance of the quote.
    /// </summary>
    public ExchangeRateSource Source { get; private set; }

    /// <summary>
    /// EF Core materialization only.
    /// </summary>
    private ExchangeRate()
    {
        BaseCurrencyCode = null!;
        QuoteCurrencyCode = null!;
    }

    private ExchangeRate(Guid id, ulong? createdBy) : base(id, createdBy)
    {
        BaseCurrencyCode = null!;
        QuoteCurrencyCode = null!;
    }

    /// <summary>
    /// Records a new historical exchange rate.
    /// </summary>
    public static ExchangeRate Create(
        Guid id,
        string baseCurrencyCode,
        string quoteCurrencyCode,
        decimal rate,
        DateTimeOffset effectiveAtUtc,
        ExchangeRateSource source = ExchangeRateSource.Manual,
        Guid? ledgerId = null,
        ulong? createdBy = null,
        DateTimeOffset occurredAtUtc = default)
    {
        var baseCode = CurrencyCode.Create(baseCurrencyCode).Value;
        var quoteCode = CurrencyCode.Create(quoteCurrencyCode).Value;
        if (baseCode == quoteCode)
            throw new ArgumentException("Base and quote currency must differ.");

        var at = DomainEventTiming.Resolve(occurredAtUtc);

        var row = new ExchangeRate(id, createdBy)
            .SetLedgerId(ledgerId)
            .SetBaseCurrencyCode(baseCode)
            .SetQuoteCurrencyCode(quoteCode)
            .SetRate(rate)
            .SetEffectiveAtUtc(effectiveAtUtc)
            .SetSource(source);

        row.RaiseDomainEvent(new ExchangeRateCreatedEvent(ledgerId, row.Id, at));
        return row;
    }

    /// <summary>
    /// Applies editable quote fields from <paramref name="input"/>.
    /// </summary>
    public void Update(ExchangeRate input, ulong? modifiedBy = null, DateTimeOffset occurredAtUtc = default)
    {
        ArgumentNullException.ThrowIfNull(input);

        if (!HasChanges(input))
            return;

        SetRate(input.Rate);
        SetEffectiveAtUtc(input.EffectiveAtUtc);
        SetSource(input.Source);

        Touch(modifiedBy);
        RaiseDomainEvent(new ExchangeRateEditedEvent(LedgerId, Id, DomainEventTiming.Resolve(occurredAtUtc)));
    }

    /// <summary>
    /// Corrects an erroneous rate before it is used in postings.
    /// </summary>
    public void CorrectRate(
        decimal rate,
        DateTimeOffset effectiveAtUtc,
        ExchangeRateSource source,
        ulong? modifiedBy = null,
        DateTimeOffset occurredAtUtc = default)
    {
        if (Rate == rate && EffectiveAtUtc == effectiveAtUtc && Source == source)
            return;

        SetRate(rate);
        SetEffectiveAtUtc(effectiveAtUtc);
        SetSource(source);
        Touch(modifiedBy);
        RaiseDomainEvent(new ExchangeRateEditedEvent(LedgerId, Id, DomainEventTiming.Resolve(occurredAtUtc)));
    }

    /// <summary>
    /// Soft-deletes the rate row.
    /// </summary>
    public void Delete(ulong? deletedBy = null, DateTimeOffset occurredAtUtc = default)
    {
        MarkAsRemoved(deletedBy);
        RaiseDomainEvent(new ExchangeRateDeletedEvent(LedgerId, Id, DomainEventTiming.Resolve(occurredAtUtc)));
    }

    internal ExchangeRate SetLedgerId(Guid? ledgerId)
    {
        LedgerId = ledgerId;
        return this;
    }

    internal ExchangeRate SetBaseCurrencyCode(string baseCurrencyCode)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(baseCurrencyCode);
        BaseCurrencyCode = baseCurrencyCode.Trim().ToUpperInvariant();
        return this;
    }

    internal ExchangeRate SetQuoteCurrencyCode(string quoteCurrencyCode)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(quoteCurrencyCode);
        QuoteCurrencyCode = quoteCurrencyCode.Trim().ToUpperInvariant();
        return this;
    }

    internal ExchangeRate SetRate(decimal rate)
    {
        if (rate <= 0m)
            throw new ArgumentOutOfRangeException(nameof(rate), "Exchange rate must be positive.");

        Rate = rate;
        return this;
    }

    internal ExchangeRate SetEffectiveAtUtc(DateTimeOffset effectiveAtUtc)
    {
        EffectiveAtUtc = effectiveAtUtc;
        return this;
    }

    internal ExchangeRate SetSource(ExchangeRateSource source)
    {
        Source = source;
        return this;
    }

    internal bool HasChanges(ExchangeRate input) =>
        Rate != input.Rate
        || EffectiveAtUtc != input.EffectiveAtUtc
        || Source != input.Source;
}