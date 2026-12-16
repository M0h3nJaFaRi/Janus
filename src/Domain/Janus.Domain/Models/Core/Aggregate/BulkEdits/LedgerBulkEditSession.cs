using Common.Domain.Collections;
using Common.Domain.Core;
using Common.Domain.Events;
using Janus.Domain.Models.Core.Abstractions;
using Janus.Domain.Models.Core.Aggregate.BulkEdits.Entities;
using Janus.Domain.Models.Core.Aggregate.BulkEdits.Enums;
using Janus.Domain.Models.Core.Aggregate.BulkEdits.Events;

namespace Janus.Domain.Models.Core.Aggregate.BulkEdits;

/// <summary>Recorded bulk edit batch with undo support (LED-15).</summary>
public sealed class LedgerBulkEditSession : AggregateRoot<Guid>, ILedgerScoped
{
    private readonly DomainCollection<LedgerBulkEditChange> _changes;

    private LedgerBulkEditSession()
    {
        _changes = new DomainCollection<LedgerBulkEditChange>();
        IdempotencyId = null!;
    }

    public Guid LedgerId { get; private set; }

    public string IdempotencyId { get; private set; }

    public LedgerBulkEditSessionStatus Status { get; private set; }

    public IReadOnlyList<LedgerBulkEditChange> Changes => _changes;

    public static LedgerBulkEditSession CreateApplied(
        Guid id,
        Guid ledgerId,
        string idempotencyId,
        IEnumerable<LedgerBulkEditChange> changes,
        ulong? createdBy = null,
        DateTimeOffset occurredAtUtc = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(idempotencyId);
        ArgumentNullException.ThrowIfNull(changes);

        var at = DomainEventTiming.Resolve(occurredAtUtc);
        var session = new LedgerBulkEditSession(id, createdBy)
            .SetLedgerId(ledgerId)
            .SetIdempotencyId(idempotencyId.Trim())
            .SetStatus(LedgerBulkEditSessionStatus.Applied);

        foreach (var change in changes)
            session._changes.Add(change);

        session.RaiseDomainEvent(new LedgerBulkEditSessionCreatedEvent(ledgerId, session.Id, at));
        return session;
    }

    public void MarkUndone(ulong? modifiedBy = null, DateTimeOffset occurredAtUtc = default)
    {
        if (Status == LedgerBulkEditSessionStatus.Undone)
            return;

        SetStatus(LedgerBulkEditSessionStatus.Undone);
        Touch(modifiedBy);
        RaiseDomainEvent(new LedgerBulkEditSessionEditedEvent(LedgerId, Id, DomainEventTiming.Resolve(occurredAtUtc)));
    }

    internal LedgerBulkEditSession SetLedgerId(Guid ledgerId)
    {
        LedgerId = ledgerId;
        return this;
    }

    internal LedgerBulkEditSession SetIdempotencyId(string idempotencyId)
    {
        IdempotencyId = idempotencyId;
        return this;
    }

    internal LedgerBulkEditSession SetStatus(LedgerBulkEditSessionStatus status)
    {
        Status = status;
        return this;
    }

    private LedgerBulkEditSession(Guid id, ulong? createdBy) : base(id, createdBy)
    {
        _changes = new DomainCollection<LedgerBulkEditChange>();
        IdempotencyId = null!;
    }
}