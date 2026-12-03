using Common.Domain.Core;
using Common.Domain.Events;
using Janus.Domain.Models.Core.Abstractions;
using Janus.Domain.Models.Core.Aggregate.BudgetEnvelopes.Events;

namespace Janus.Domain.Models.Core.Aggregate.BudgetEnvelopes;

/// <summary>
/// Named envelope bucket for envelope-style budgeting (BUD-02).
/// </summary>
public sealed class BudgetEnvelope : AggregateRoot<Guid>, ILedgerScoped
{
    private BudgetEnvelope() { }

    /// <inheritdoc />
    public Guid LedgerId { get; private set; }

    /// <summary>User-visible envelope label.</summary>
    public string Name { get; private set; } = null!;

    /// <summary>Optional ledger category used to roll up expense activity.</summary>
    public Guid? CategoryId { get; private set; }

    /// <summary>Sort order within the ledger.</summary>
    public int SortOrder { get; private set; }

    /// <summary>
    /// Creates a ledger envelope.
    /// </summary>
    public static BudgetEnvelope Create(
        Guid id,
        Guid ledgerId,
        string name,
        Guid? categoryId = null,
        int sortOrder = 0,
        ulong? createdBy = null,
        DateTimeOffset occurredAtUtc = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        var at = DomainEventTiming.Resolve(occurredAtUtc);
        var envelope = new BudgetEnvelope(id, createdBy)
        {
            LedgerId = ledgerId,
            Name = name.Trim(),
            CategoryId = categoryId,
            SortOrder = sortOrder,
        };

        envelope.RaiseDomainEvent(new BudgetEnvelopeCreatedEvent(ledgerId, envelope.Id, at));
        return envelope;
    }

    /// <summary>
    /// Updates display metadata and optional category link.
    /// </summary>
    public void Update(string name, Guid? categoryId, int sortOrder, ulong? modifiedBy = null, DateTimeOffset occurredAtUtc = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        Name = name.Trim();
        CategoryId = categoryId;
        SortOrder = sortOrder;
        Touch(modifiedBy);

        var at = DomainEventTiming.Resolve(occurredAtUtc);
        RaiseDomainEvent(new BudgetEnvelopeEditedEvent(LedgerId, Id, at));
    }

    /// <summary>Soft-deletes the envelope.</summary>
    public void Delete(ulong? deletedBy = null, DateTimeOffset occurredAtUtc = default)
    {
        MarkAsRemoved(deletedBy);
        var at = DomainEventTiming.Resolve(occurredAtUtc);
        RaiseDomainEvent(new BudgetEnvelopeDeletedEvent(LedgerId, Id, at));
    }

    private BudgetEnvelope(Guid id, ulong? createdBy) : base(id, createdBy) { }
}