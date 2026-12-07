using Common.Domain.Core;
using Common.Domain.Events;
using Janus.Domain.Models.Core.Aggregate.MarketQuotes.Enums;
using Janus.Domain.Models.Core.Aggregate.MarketQuotes.Events;

namespace Janus.Domain.Models.Core.Aggregate.MarketQuotes;

/// <summary>Historical commodity price row (append-only); gold gram in AST-08.</summary>
public sealed class CommodityQuote : AggregateRoot<Guid>
{
  /// <summary>Optional ledger override; null is platform-wide.</summary>
  public Guid? LedgerId { get; private set; }

  /// <summary>Commodity identifier.</summary>
  public CommodityKind Kind { get; private set; }

  /// <summary>ISO currency code for <see cref="PricePerGramInQuoteCurrency"/>.</summary>
  public string QuoteCurrencyCode { get; private set; }

  /// <summary>Price of one gram in <see cref="QuoteCurrencyCode"/>.</summary>
  public decimal PricePerGramInQuoteCurrency { get; private set; }

  /// <summary>Civil date from which this quote applies (inclusive, carry-forward).</summary>
  public DateOnly EffectiveOn { get; private set; }

  /// <summary>Quote source.</summary>
  public MarketQuoteSource Source { get; private set; }

    /// <summary>
    /// EF Core materialization only.
    /// </summary>
  private CommodityQuote()
  {
    QuoteCurrencyCode = null!;
  }

  private CommodityQuote(Guid id, ulong? createdBy) : base(id, createdBy)
  {
    QuoteCurrencyCode = null!;
  }

  /// <summary>Records a commodity quote observation.</summary>
  public static CommodityQuote Create(
      Guid id,
      CommodityKind kind,
      string quoteCurrencyCode,
      decimal pricePerGram,
      DateOnly effectiveOn,
      MarketQuoteSource source = MarketQuoteSource.Manual,
      Guid? ledgerId = null,
      ulong? createdBy = null,
      DateTimeOffset occurredAtUtc = default)
  {
    var at = DomainEventTiming.Resolve(occurredAtUtc);

    var quote = new CommodityQuote(id, createdBy)
        .SetLedgerId(ledgerId)
        .SetKind(kind)
        .SetQuoteCurrencyCode(quoteCurrencyCode)
        .SetPricePerGramInQuoteCurrency(pricePerGram)
        .SetEffectiveOn(effectiveOn)
        .SetSource(source);

    quote.RaiseDomainEvent(new CommodityQuoteCreatedEvent(quote.LedgerId, quote.Id, at));
    return quote;
  }

  /// <summary>
  /// Applies editable fields from <paramref name="input"/>.
  /// </summary>
  public void Update(CommodityQuote input, ulong? modifiedBy = null, DateTimeOffset occurredAtUtc = default)
  {
    ArgumentNullException.ThrowIfNull(input);

    if (!HasChanges(input))
      return;

    SetKind(input.Kind);
    SetQuoteCurrencyCode(input.QuoteCurrencyCode);
    SetPricePerGramInQuoteCurrency(input.PricePerGramInQuoteCurrency);
    SetEffectiveOn(input.EffectiveOn);
    SetSource(input.Source);

    Touch(modifiedBy);
    RaiseDomainEvent(new CommodityQuoteEditedEvent(LedgerId, Id, DomainEventTiming.Resolve(occurredAtUtc)));
  }

  /// <summary>Soft-deletes the quote row.</summary>
  public void Delete(ulong? deletedBy = null, DateTimeOffset occurredAtUtc = default)
  {
    MarkAsRemoved(deletedBy);
    RaiseDomainEvent(new CommodityQuoteDeletedEvent(LedgerId, Id, DomainEventTiming.Resolve(occurredAtUtc)));
  }

  internal CommodityQuote SetLedgerId(Guid? ledgerId)
  {
    LedgerId = ledgerId;
    return this;
  }

  internal CommodityQuote SetKind(CommodityKind kind)
  {
    Kind = kind;
    return this;
  }

  internal CommodityQuote SetQuoteCurrencyCode(string quoteCurrencyCode)
  {
    ArgumentException.ThrowIfNullOrWhiteSpace(quoteCurrencyCode);
    QuoteCurrencyCode = quoteCurrencyCode.Trim().ToUpperInvariant();
    return this;
  }

  internal CommodityQuote SetPricePerGramInQuoteCurrency(decimal pricePerGram)
  {
    if (pricePerGram <= 0m)
      throw new ArgumentOutOfRangeException(nameof(pricePerGram));

    PricePerGramInQuoteCurrency = pricePerGram;
    return this;
  }

  internal CommodityQuote SetEffectiveOn(DateOnly effectiveOn)
  {
    EffectiveOn = effectiveOn;
    return this;
  }

  internal CommodityQuote SetSource(MarketQuoteSource source)
  {
    Source = source;
    return this;
  }

  internal bool HasChanges(CommodityQuote input) =>
      Kind != input.Kind
      || QuoteCurrencyCode != input.QuoteCurrencyCode
      || PricePerGramInQuoteCurrency != input.PricePerGramInQuoteCurrency
      || EffectiveOn != input.EffectiveOn
      || Source != input.Source;
}