using Common.Domain.Events;

namespace Janus.Domain.Models.Core.Aggregate.Ingestion.Events;

/// <summary>
/// Raised when an import profile is edited.
/// </summary>
public sealed record ImportProfileEditedEvent(Guid LedgerId, Guid ImportProfileId, DateTimeOffset OccurredAtUtc)
    : DomainEvent(OccurredAtUtc);