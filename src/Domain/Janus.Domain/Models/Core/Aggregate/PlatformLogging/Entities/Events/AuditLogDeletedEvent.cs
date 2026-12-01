using Janus.Domain.Models.Core.Events;

namespace Janus.Domain.Models.Core.Aggregate.PlatformLogging.Entities.Events;

/// <summary>
/// Raised when an audit log row is removed (not used in M0; audit rows are append-only).
/// </summary>
public sealed record AuditLogDeletedEvent(
    Guid LedgerId,
    Guid AuditLogId,
    DateTimeOffset OccurredAtUtc)
    : JanusDomainEvent(OccurredAtUtc);