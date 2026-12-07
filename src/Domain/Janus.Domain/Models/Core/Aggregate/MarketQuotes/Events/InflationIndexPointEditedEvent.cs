using Common.Domain.Events;

namespace Janus.Domain.Models.Core.Aggregate.MarketQuotes.Events;

/// <summary>
/// Raised when an inflation index point is corrected.
/// </summary>
public sealed record InflationIndexPointEditedEvent(
    Guid? LedgerId,
    Guid InflationIndexPointId,
    DateTimeOffset OccurredAtUtc) : DomainEvent(OccurredAtUtc);