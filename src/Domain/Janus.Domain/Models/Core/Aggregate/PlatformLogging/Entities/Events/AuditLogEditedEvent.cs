using Janus.Domain.Models.Core.Events;

namespace Janus.Domain.Models.Core.Aggregate.PlatformLogging.Entities.Events;

/// <summary>
/// Raised when an audit log row is amended (not used in M0; audit rows are append-only).
/// </summary>
public sealed record AuditLogEditedEvent(
    Guid LedgerId,
    Guid AuditLogId,
    DateTimeOffset OccurredAtUtc)
    : JanusDomainEvent(OccurredAtUtc);