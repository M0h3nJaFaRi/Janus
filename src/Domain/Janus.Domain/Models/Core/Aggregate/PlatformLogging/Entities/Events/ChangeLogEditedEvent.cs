using Common.Domain.Events;

namespace Janus.Domain.Models.Core.Aggregate.PlatformLogging.Entities.Events;

/// <summary>
/// Defines the sync cursor edited payload (not raised in M0).
/// </summary>
public sealed record ChangeLogEditedEvent(
    Guid LedgerId,
    Guid ChangeLogId,
    DateTimeOffset OccurredAtUtc)
    : DomainEvent(OccurredAtUtc);