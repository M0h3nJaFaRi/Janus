using Janus.Domain.Models.Core.Abstractions;

namespace Janus.Domain.Models.Core.Aggregate.PlatformLogging.Entities;

/// <summary>
/// Per-ledger monotonic sync cursor entry (PLT-06, ADR 0005). Not a standard <see cref="Entity{TId}"/> (composite key).
/// </summary>
public sealed class ChangeLog : ILedgerScoped
{
    public Guid LedgerId { get; private set; }

    public ulong Seq { get; private set; }

    public Guid ChangeId { get; private set; }

    public string EntityType { get; private set; } = string.Empty;

    public Guid EntityId { get; private set; }

    public string Operation { get; private set; } = string.Empty;

    public DateTimeOffset OccurredAt { get; private set; }

    public Guid? AuditLogId { get; private set; }

    private ChangeLog() { }

    public static ChangeLog Create(
        Guid ledgerId,
        ulong seq,
        Guid changeId,
        string entityType,
        Guid entityId,
        string operation,
        DateTimeOffset occurredAt,
        Guid? auditLogId = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(entityType);
        ArgumentException.ThrowIfNullOrWhiteSpace(operation);

        return new ChangeLog
        {
            LedgerId = ledgerId,
            Seq = seq,
            ChangeId = changeId,
            EntityType = entityType.Trim(),
            EntityId = entityId,
            Operation = operation.Trim(),
            OccurredAt = occurredAt,
            AuditLogId = auditLogId,
        };
    }
}