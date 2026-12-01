using Common.Domain.Core;
using Common.Domain.Events;
using Janus.Domain.Models.Core.Abstractions;
using Janus.Domain.Models.Core.Aggregate.PlatformLogging.Entities.Events;
using Janus.Domain.Models.Core.Events;

namespace Janus.Domain.Models.Core.Aggregate.PlatformLogging.Entities;

/// <summary>
/// Append-only compliance audit row for mutating operations (PLT-01, ADR 0005).
/// </summary>
public sealed class AuditLog : Entity<Guid>, ILedgerScoped
{
    private readonly List<IDomainEvent> _domainEvents = [];

    /// <summary>
    /// Pending domain events raised by this entity.
    /// </summary>
    public IReadOnlyCollection<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();

    /// <summary>
    /// Ledger context of the change.
    /// </summary>
    public Guid LedgerId { get; private set; }

    /// <summary>
    /// Logical type name of the affected entity (e.g. journal_entry).
    /// </summary>
    public string EntityType { get; private set; }

    /// <summary>
    /// Identifier of the affected entity.
    /// </summary>
    public Guid EntityId { get; private set; }

    /// <summary>
    /// Verb describing the mutation (create, update, delete, post, …).
    /// </summary>
    public string Action { get; private set; }

    /// <summary>
    /// User who performed the action when known.
    /// </summary>
    public Guid? ActorUserId { get; private set; }

    /// <summary>
    /// UTC time when the change occurred.
    /// </summary>
    public DateTimeOffset OccurredAt { get; private set; }

    /// <summary>
    /// Request or idempotency trace identifier.
    /// </summary>
    public string? CorrelationId { get; private set; }

    /// <summary>
    /// Redacted JSON snapshot of changed fields (no secrets).
    /// </summary>
    public string PayloadJson { get; private set; }

    /// <summary>
    /// EF Core materialization only.
    /// </summary>
    private AuditLog()
    {
        EntityType = null!;
        Action = null!;
        PayloadJson = null!;
    }

    /// <summary>
    /// Creates an audit log row for a successful mutation.
    /// </summary>
    /// <param name="occurredAtUtc">UTC time for the created event; defaults to <paramref name="occurredAt"/> when omitted.</param>
    public static AuditLog Create(
        Guid id,
        Guid ledgerId,
        string entityType,
        Guid entityId,
        string action,
        DateTimeOffset occurredAt,
        string payloadJson,
        Guid? actorUserId = null,
        string? correlationId = null,
        DateTimeOffset occurredAtUtc = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(entityType);
        ArgumentException.ThrowIfNullOrWhiteSpace(action);
        ArgumentException.ThrowIfNullOrWhiteSpace(payloadJson);

        var eventAt = DomainEventTiming.Resolve(occurredAtUtc == default ? occurredAt : occurredAtUtc);

        var row = new AuditLog(id)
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

        EntityDomainEventSupport.Raise(
            row._domainEvents,
            new AuditLogCreatedEvent(ledgerId, row.Id, eventAt));

        return row;
    }

    /// <summary>
    /// Returns and clears pending domain events for dispatch.
    /// </summary>
    public IReadOnlyCollection<IDomainEvent> DequeueDomainEvents() =>
        EntityDomainEventSupport.Dequeue(_domainEvents);

    private AuditLog(Guid id) : base(id)
    {
        EntityType = null!;
        Action = null!;
        PayloadJson = null!;
    }
}