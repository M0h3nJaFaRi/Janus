using Common.Domain.Events;

namespace Janus.Domain.Models.Core.Aggregate.Ingestion.Events;

/// <summary>
/// Raised when an import profile is created.
/// </summary>
public sealed record ImportProfileCreatedEvent(Guid LedgerId, Guid ImportProfileId, DateTimeOffset OccurredAtUtc)
    : DomainEvent(OccurredAtUtc);