using Common.Domain.Events;

namespace Janus.Domain.Models.Core.Aggregate.Ingestion.Events;

/// <summary>
/// Raised when an import profile is soft-deleted.
/// </summary>
public sealed record ImportProfileDeletedEvent(Guid LedgerId, Guid ImportProfileId, DateTimeOffset OccurredAtUtc)
    : DomainEvent(OccurredAtUtc);