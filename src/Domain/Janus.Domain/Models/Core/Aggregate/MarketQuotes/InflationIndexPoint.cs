using Common.Domain.Core;
using Janus.Domain.Models.Core.Aggregate.MarketQuotes.Enums;

namespace Janus.Domain.Models.Core.Aggregate.MarketQuotes;

/// <summary>Manual or CPI inflation index observation (AST-08).</summary>
public sealed class InflationIndexPoint : AggregateRoot<Guid>
{
  /// <summary>Optional ledger scope; null uses platform series.</summary>
  public Guid? LedgerId { get; private set; }

  /// <summary>Civil effective date (carry-forward).</summary>
  public DateOnly EffectiveOn { get; private set; }

  /// <summary>Index level (positive).</summary>
  public decimal IndexValue { get; private set; }

  /// <summary>Provenance.</summary>
  public MarketQuoteSource Source { get; private set; }

  private InflationIndexPoint()
  {
  }

  /// <summary>Records an inflation index point.</summary>
  public static InflationIndexPoint Create(
      Guid id,
      DateOnly effectiveOn,
      decimal indexValue,
      MarketQuoteSource source = MarketQuoteSource.Manual,
      Guid? ledgerId = null,
      ulong? createdBy = null,
      DateTimeOffset occurredAtUtc = default)
  {
    if (indexValue <= 0m)
      throw new ArgumentOutOfRangeException(nameof(indexValue));

    return new InflationIndexPoint(id, createdBy)
    {
      LedgerId = ledgerId,
      EffectiveOn = effectiveOn,
      IndexValue = indexValue,
      Source = source,
    };
  }

  private InflationIndexPoint(Guid id, ulong? createdBy) : base(id, createdBy)
  {
  }
}