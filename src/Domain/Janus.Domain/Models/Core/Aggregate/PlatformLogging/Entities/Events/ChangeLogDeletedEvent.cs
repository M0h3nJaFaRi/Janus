using Janus.Domain.Models.Core.Events;

namespace Janus.Domain.Models.Core.Aggregate.PlatformLogging.Entities.Events;

/// <summary>
/// Defines the sync cursor deleted payload (not raised in M0).
/// </summary>
public sealed record ChangeLogDeletedEvent(
    Guid LedgerId,
    Guid ChangeLogId,
    DateTimeOffset OccurredAtUtc)
    : JanusDomainEvent(OccurredAtUtc);