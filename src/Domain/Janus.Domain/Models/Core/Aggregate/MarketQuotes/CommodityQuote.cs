using Common.Domain.Core;
using Janus.Domain.Models.Core.Aggregate.MarketQuotes.Enums;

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

  private CommodityQuote()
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
    if (pricePerGram <= 0m)
      throw new ArgumentOutOfRangeException(nameof(pricePerGram));

    return new CommodityQuote(id, createdBy)
    {
      LedgerId = ledgerId,
      Kind = kind,
      QuoteCurrencyCode = quoteCurrencyCode.Trim().ToUpperInvariant(),
      PricePerGramInQuoteCurrency = pricePerGram,
      EffectiveOn = effectiveOn,
      Source = source,
    };
  }

  private CommodityQuote(Guid id, ulong? createdBy) : base(id, createdBy)
  {
    QuoteCurrencyCode = null!;
  }
}