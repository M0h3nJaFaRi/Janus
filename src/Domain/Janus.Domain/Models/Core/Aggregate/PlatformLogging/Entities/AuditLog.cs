using Common.Domain.Core;
using Janus.Domain.Models.Core.Abstractions;

namespace Janus.Domain.Models.Core.Aggregate.PlatformLogging.Entities;

/// <summary>
/// Append-only compliance audit row (PLT-01, ADR 0005).
/// </summary>
public sealed class AuditLog : Entity<Guid>, ILedgerScoped
{
    public Guid LedgerId { get; private set; }

    public string EntityType { get; private set; } = string.Empty;

    public Guid EntityId { get; private set; }

    public string Action { get; private set; } = string.Empty;

    public Guid? ActorUserId { get; private set; }

    public DateTimeOffset OccurredAt { get; private set; }

    public string? CorrelationId { get; private set; }

    public string PayloadJson { get; private set; } = "{}";

    private AuditLog() { }

    public static AuditLog Create(
        Guid id,
        Guid ledgerId,
        string entityType,
        Guid entityId,
        string action,
        DateTimeOffset occurredAt,
        string payloadJson,
        Guid? actorUserId = null,
        string? correlationId = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(entityType);
        ArgumentException.ThrowIfNullOrWhiteSpace(action);
        ArgumentException.ThrowIfNullOrWhiteSpace(payloadJson);

        return new AuditLog(id)
        {
            LedgerId = ledgerId,
            EntityType = entityType.Trim(),
            EntityId = entityId,
            Action = action.Trim(),
            ActorUserId = actorUserId,
            OccurredAt = occurredAt,
            CorrelationId = string.IsNullOrWhiteSpace(correlationId) ? null : correlationId.Trim(),
            PayloadJson = payloadJson,
        };
    }

    private AuditLog(Guid id) : base(id) { }
}