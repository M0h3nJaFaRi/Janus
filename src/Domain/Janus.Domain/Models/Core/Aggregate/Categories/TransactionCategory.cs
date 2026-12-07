using Common.Domain.Core;
using Common.Domain.Events;
using Janus.Domain.Models.Core.Abstractions;
using Janus.Domain.Models.Core.Aggregate.Categories.Events;

namespace Janus.Domain.Models.Core.Aggregate.Categories;

/// <summary>
/// Hierarchical user category for classifying ledger transactions (LED-04).
/// </summary>
public sealed class TransactionCategory : AggregateRoot<Guid>, ILedgerScoped
{
    /// <summary>
    /// EF Core materialization only.
    /// </summary>
    private TransactionCategory()
    {
        Name = null!;
    }

    private TransactionCategory(Guid id, ulong? createdBy) : base(id, createdBy)
    {
        Name = null!;
    }

    /// <inheritdoc />
    public Guid LedgerId { get; private set; }

    /// <summary>Display name.</summary>
    public string Name { get; private set; }

    /// <summary>Adjacency-list parent for hierarchy.</summary>
    public Guid? ParentId { get; private set; }

    /// <summary>Sort order among siblings.</summary>
    public int SortOrder { get; private set; }

    /// <summary>
    /// Creates a category within a ledger.
    /// </summary>
    public static TransactionCategory Create(
        Guid id,
        Guid ledgerId,
        string name,
        Guid? parentId = null,
        int sortOrder = 0,
        ulong? createdBy = null,
        DateTimeOffset occurredAtUtc = default)
    {
        var at = DomainEventTiming.Resolve(occurredAtUtc);

        var category = new TransactionCategory(id, createdBy)
            .SetLedgerId(ledgerId)
            .SetName(name)
            .SetParentId(parentId)
            .SetSortOrder(sortOrder);

        category.RaiseDomainEvent(new TransactionCategoryCreatedEvent(category.LedgerId, category.Id, at));
        return category;
    }

    /// <summary>
    /// Applies editable fields from <paramref name="input"/>.
    /// </summary>
    public void Update(TransactionCategory input, ulong? modifiedBy = null, DateTimeOffset occurredAtUtc = default)
    {
        ArgumentNullException.ThrowIfNull(input);

        if (!HasChanges(input))
            return;

        SetName(input.Name);
        SetParentId(input.ParentId);
        SetSortOrder(input.SortOrder);

        Touch(modifiedBy);
        RaiseDomainEvent(new TransactionCategoryEditedEvent(LedgerId, Id, DomainEventTiming.Resolve(occurredAtUtc)));
    }

    /// <summary>Soft-deletes the category.</summary>
    public void Delete(ulong? deletedBy = null, DateTimeOffset occurredAtUtc = default)
    {
        MarkAsRemoved(deletedBy);
        RaiseDomainEvent(new TransactionCategoryDeletedEvent(LedgerId, Id, DomainEventTiming.Resolve(occurredAtUtc)));
    }

    internal TransactionCategory SetLedgerId(Guid ledgerId)
    {
        LedgerId = ledgerId;
        return this;
    }

    internal TransactionCategory SetName(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        Name = name.Trim();
        return this;
    }

    internal TransactionCategory SetParentId(Guid? parentId)
    {
        ParentId = parentId;
        return this;
    }

    internal TransactionCategory SetSortOrder(int sortOrder)
    {
        SortOrder = sortOrder;
        return this;
    }

    internal bool HasChanges(TransactionCategory input) =>
        Name != input.Name
        || ParentId != input.ParentId
        || SortOrder != input.SortOrder;
}