using Janus.Domain.Models.Core.Abstractions;

namespace Janus.Domain.Models.Core.Aggregate.PlatformLogging.Entities;

/// <summary>
/// Per-ledger monotonic sync cursor entry (PLT-06, ADR 0005).
/// Not a <see cref="Common.Domain.Core.Entity{TId}"/> or <see cref="Common.Domain.Core.AggregateRoot{TId}"/>:
/// event types exist under <c>Events/</c> for schema symmetry; M0 does not raise domain events here (persistence/interceptor owns the write path).
/// </summary>
public sealed class ChangeLog : ILedgerScoped
{
    /// <summary>
    /// Ledger whose sequence is advanced.
    /// </summary>
    public Guid LedgerId { get; private set; }

    /// <summary>
    /// Monotonic sequence number within <see cref="LedgerId"/>.
    /// </summary>
    public ulong Seq { get; private set; }

    /// <summary>
    /// Unique id for this change event (UUIDv7).
    /// </summary>
    public Guid ChangeId { get; private set; }

    /// <summary>
    /// Logical type name of the affected entity.
    /// </summary>
    public string EntityType { get; private set; }

    /// <summary>
    /// Identifier of the affected entity.
    /// </summary>
    public Guid EntityId { get; private set; }

    /// <summary>
    /// Sync operation verb (upsert or delete).
    /// </summary>
    public string Operation { get; private set; }

    /// <summary>
    /// UTC time when the change occurred.
    /// </summary>
    public DateTimeOffset OccurredAt { get; private set; }

    /// <summary>
    /// Optional link to a related <see cref="AuditLog"/> row.
    /// </summary>
    public Guid? AuditLogId { get; private set; }

    /// <summary>
    /// EF Core materialization only.
    /// </summary>
    private ChangeLog()
    {
        EntityType = null!;
        Operation = null!;
    }

    /// <summary>
    /// Creates a change-log cursor row for sync clients.
    /// </summary>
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