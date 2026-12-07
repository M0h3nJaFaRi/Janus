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
    /// <summary>EF Core materialization only.</summary>
    private BudgetEnvelope()
    {
        Name = null!;
    }

    private BudgetEnvelope(Guid id, ulong? createdBy) : base(id, createdBy)
    {
        Name = null!;
    }

    /// <inheritdoc />
    public Guid LedgerId { get; private set; }

    /// <summary>User-visible envelope label.</summary>
    public string Name { get; private set; }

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
        var at = DomainEventTiming.Resolve(occurredAtUtc);

        var envelope = new BudgetEnvelope(id, createdBy)
            .SetLedgerId(ledgerId)
            .SetName(name)
            .SetCategoryId(categoryId)
            .SetSortOrder(sortOrder);

        envelope.RaiseDomainEvent(new BudgetEnvelopeCreatedEvent(ledgerId, envelope.Id, at));
        return envelope;
    }

    /// <summary>
    /// Applies editable fields from <paramref name="input"/>.
    /// </summary>
    public void Update(BudgetEnvelope input, ulong? modifiedBy = null, DateTimeOffset occurredAtUtc = default)
    {
        ArgumentNullException.ThrowIfNull(input);

        if (!HasChanges(input))
            return;

        SetName(input.Name);
        SetCategoryId(input.CategoryId);
        SetSortOrder(input.SortOrder);

        Touch(modifiedBy);
        RaiseDomainEvent(new BudgetEnvelopeEditedEvent(LedgerId, Id, DomainEventTiming.Resolve(occurredAtUtc)));
    }

    /// <summary>Soft-deletes the envelope.</summary>
    public void Delete(ulong? deletedBy = null, DateTimeOffset occurredAtUtc = default)
    {
        MarkAsRemoved(deletedBy);
        RaiseDomainEvent(new BudgetEnvelopeDeletedEvent(LedgerId, Id, DomainEventTiming.Resolve(occurredAtUtc)));
    }

    internal BudgetEnvelope SetLedgerId(Guid ledgerId)
    {
        LedgerId = ledgerId;
        return this;
    }

    internal BudgetEnvelope SetName(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        Name = name.Trim();
        return this;
    }

    internal BudgetEnvelope SetCategoryId(Guid? categoryId)
    {
        CategoryId = categoryId;
        return this;
    }

    internal BudgetEnvelope SetSortOrder(int sortOrder)
    {
        SortOrder = sortOrder;
        return this;
    }

    internal bool HasChanges(BudgetEnvelope input) =>
        Name != input.Name
        || CategoryId != input.CategoryId
        || SortOrder != input.SortOrder;
}