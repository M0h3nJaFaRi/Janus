using Common.Domain.Events;

namespace Janus.Domain.Models.Core.Aggregate.MarketQuotes.Events;

/// <summary>
/// Raised when an inflation index point is recorded.
/// </summary>
public sealed record InflationIndexPointCreatedEvent(
    Guid? LedgerId,
    Guid InflationIndexPointId,
    DateTimeOffset OccurredAtUtc) : DomainEvent(OccurredAtUtc);