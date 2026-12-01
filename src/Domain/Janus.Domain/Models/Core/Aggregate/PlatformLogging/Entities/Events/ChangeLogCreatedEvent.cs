using Janus.Domain.Models.Core.Events;

namespace Janus.Domain.Models.Core.Aggregate.PlatformLogging.Entities.Events;

/// <summary>
/// Defines the sync cursor created payload (M0: ChangeLog is not an Entity; types exist for a future entity mapping).
/// </summary>
public sealed record ChangeLogCreatedEvent(
    Guid LedgerId,
    Guid ChangeLogId,
    DateTimeOffset OccurredAtUtc)
    : JanusDomainEvent(OccurredAtUtc);