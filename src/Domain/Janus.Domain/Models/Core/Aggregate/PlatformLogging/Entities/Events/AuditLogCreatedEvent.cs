using Janus.Domain.Models.Core.Events;

namespace Janus.Domain.Models.Core.Aggregate.PlatformLogging.Entities.Events;

/// <summary>
/// Raised when an audit log row is recorded for a mutation.
/// </summary>
public sealed record AuditLogCreatedEvent(
    Guid LedgerId,
    Guid AuditLogId,
    DateTimeOffset OccurredAtUtc)
    : JanusDomainEvent(OccurredAtUtc);