using Common.Domain.Core;
using Common.Domain.Events;
using Janus.Domain.Models.Core.Aggregate.MarketQuotes.Enums;
using Janus.Domain.Models.Core.Aggregate.MarketQuotes.Events;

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

    /// <summary>
    /// EF Core materialization only.
    /// </summary>
  private InflationIndexPoint()
  {
  }

  private InflationIndexPoint(Guid id, ulong? createdBy) : base(id, createdBy)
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
    var at = DomainEventTiming.Resolve(occurredAtUtc);

    var point = new InflationIndexPoint(id, createdBy)
        .SetLedgerId(ledgerId)
        .SetEffectiveOn(effectiveOn)
        .SetIndexValue(indexValue)
        .SetSource(source);

    point.RaiseDomainEvent(new InflationIndexPointCreatedEvent(point.LedgerId, point.Id, at));
    return point;
  }

  /// <summary>
  /// Applies editable fields from <paramref name="input"/>.
  /// </summary>
  public void Update(InflationIndexPoint input, ulong? modifiedBy = null, DateTimeOffset occurredAtUtc = default)
  {
    ArgumentNullException.ThrowIfNull(input);

    if (!HasChanges(input))
      return;

    SetEffectiveOn(input.EffectiveOn);
    SetIndexValue(input.IndexValue);
    SetSource(input.Source);

    Touch(modifiedBy);
    RaiseDomainEvent(new InflationIndexPointEditedEvent(LedgerId, Id, DomainEventTiming.Resolve(occurredAtUtc)));
  }

  /// <summary>Soft-deletes the index point.</summary>
  public void Delete(ulong? deletedBy = null, DateTimeOffset occurredAtUtc = default)
  {
    MarkAsRemoved(deletedBy);
    RaiseDomainEvent(new InflationIndexPointDeletedEvent(LedgerId, Id, DomainEventTiming.Resolve(occurredAtUtc)));
  }

  internal InflationIndexPoint SetLedgerId(Guid? ledgerId)
  {
    LedgerId = ledgerId;
    return this;
  }

  internal InflationIndexPoint SetEffectiveOn(DateOnly effectiveOn)
  {
    EffectiveOn = effectiveOn;
    return this;
  }

  internal InflationIndexPoint SetIndexValue(decimal indexValue)
  {
    if (indexValue <= 0m)
      throw new ArgumentOutOfRangeException(nameof(indexValue));

    IndexValue = indexValue;
    return this;
  }

  internal InflationIndexPoint SetSource(MarketQuoteSource source)
  {
    Source = source;
    return this;
  }

  internal bool HasChanges(InflationIndexPoint input) =>
      EffectiveOn != input.EffectiveOn
      || IndexValue != input.IndexValue
      || Source != input.Source;
}