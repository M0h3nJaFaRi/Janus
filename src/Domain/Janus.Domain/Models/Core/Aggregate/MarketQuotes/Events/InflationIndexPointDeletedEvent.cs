using Common.Domain.Events;

namespace Janus.Domain.Models.Core.Aggregate.MarketQuotes.Events;

/// <summary>
/// Raised when an inflation index point is soft-deleted.
/// </summary>
public sealed record InflationIndexPointDeletedEvent(
    Guid? LedgerId,
    Guid InflationIndexPointId,
    DateTimeOffset OccurredAtUtc) : DomainEvent(OccurredAtUtc);