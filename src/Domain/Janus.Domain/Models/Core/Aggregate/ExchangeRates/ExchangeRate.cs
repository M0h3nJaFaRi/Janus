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

    private ExchangeRate()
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
        if (rate <= 0m)
            throw new ArgumentOutOfRangeException(nameof(rate), "Exchange rate must be positive.");

        var baseCode = CurrencyCode.Create(baseCurrencyCode).Value;
        var quoteCode = CurrencyCode.Create(quoteCurrencyCode).Value;
        if (baseCode == quoteCode)
            throw new ArgumentException("Base and quote currency must differ.");

        var at = DomainEventTiming.Resolve(occurredAtUtc);

        var row = new ExchangeRate(id, createdBy)
        {
            LedgerId = ledgerId,
            BaseCurrencyCode = baseCode,
            QuoteCurrencyCode = quoteCode,
            Rate = rate,
            EffectiveAtUtc = effectiveAtUtc,
            Source = source,
        };

        row.RaiseDomainEvent(new ExchangeRateCreatedEvent(ledgerId, row.Id, at));
        return row;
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
        if (rate <= 0m)
            throw new ArgumentOutOfRangeException(nameof(rate), "Exchange rate must be positive.");

        Rate = rate;
        EffectiveAtUtc = effectiveAtUtc;
        Source = source;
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

    private ExchangeRate(Guid id, ulong? createdBy) : base(id, createdBy)
    {
        BaseCurrencyCode = null!;
        QuoteCurrencyCode = null!;
    }
}