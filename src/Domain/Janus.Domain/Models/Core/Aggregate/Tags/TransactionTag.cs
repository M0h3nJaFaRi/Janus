using Common.Domain.Core;
using Common.Domain.Events;
using Janus.Domain.Models.Core.Abstractions;
using Janus.Domain.Models.Core.Aggregate.Tags.Events;

namespace Janus.Domain.Models.Core.Aggregate.Tags;

/// <summary>
/// Free-form tag on ledger transactions (LED-05).
/// </summary>
public sealed class TransactionTag : AggregateRoot<Guid>, ILedgerScoped
{
    /// <summary>
    /// EF Core materialization only.
    /// </summary>
    private TransactionTag()
    {
        Name = null!;
    }

    private TransactionTag(Guid id, ulong? createdBy) : base(id, createdBy)
    {
        Name = null!;
    }

    /// <inheritdoc />
    public Guid LedgerId { get; private set; }

    /// <summary>Case-insensitive unique name per ledger (enforced in application).</summary>
    public string Name { get; private set; }

    /// <summary>When true, expenses with this tag appear on RPT-07.</summary>
    public bool IsTaxDeductible { get; private set; }

    /// <summary>
    /// Creates a transaction tag within a ledger.
    /// </summary>
    public static TransactionTag Create(
        Guid id,
        Guid ledgerId,
        string name,
        bool isTaxDeductible = false,
        ulong? createdBy = null,
        DateTimeOffset occurredAtUtc = default)
    {
        var at = DomainEventTiming.Resolve(occurredAtUtc);

        var tag = new TransactionTag(id, createdBy)
            .SetLedgerId(ledgerId)
            .SetName(name)
            .SetIsTaxDeductible(isTaxDeductible);

        tag.RaiseDomainEvent(new TransactionTagCreatedEvent(tag.LedgerId, tag.Id, at));
        return tag;
    }

    /// <summary>
    /// Applies editable fields from <paramref name="input"/>.
    /// </summary>
    public void Update(TransactionTag input, ulong? modifiedBy = null, DateTimeOffset occurredAtUtc = default)
    {
        ArgumentNullException.ThrowIfNull(input);

        if (!HasChanges(input))
            return;

        SetName(input.Name);
        SetIsTaxDeductible(input.IsTaxDeductible);

        Touch(modifiedBy);
        RaiseDomainEvent(new TransactionTagEditedEvent(LedgerId, Id, DomainEventTiming.Resolve(occurredAtUtc)));
    }

    /// <summary>
    /// Soft-deletes the tag.
    /// </summary>
    public void Delete(ulong? deletedBy = null, DateTimeOffset occurredAtUtc = default)
    {
        MarkAsRemoved(deletedBy);
        RaiseDomainEvent(new TransactionTagDeletedEvent(LedgerId, Id, DomainEventTiming.Resolve(occurredAtUtc)));
    }

    /// <summary>
    /// Updates the tax-deductible flag (RPT-07).
    /// </summary>
    public void SetTaxDeductible(bool isTaxDeductible, ulong? modifiedBy = null, DateTimeOffset occurredAtUtc = default)
    {
        if (IsTaxDeductible == isTaxDeductible)
            return;

        SetIsTaxDeductible(isTaxDeductible);
        Touch(modifiedBy);
        RaiseDomainEvent(new TransactionTagEditedEvent(LedgerId, Id, DomainEventTiming.Resolve(occurredAtUtc)));
    }

    /// <summary>
    /// Renames the tag.
    /// </summary>
    public void Rename(string name, ulong? modifiedBy = null, DateTimeOffset occurredAtUtc = default)
    {
        if (Name == name.Trim())
            return;

        SetName(name);
        Touch(modifiedBy);
        RaiseDomainEvent(new TransactionTagEditedEvent(LedgerId, Id, DomainEventTiming.Resolve(occurredAtUtc)));
    }

    internal TransactionTag SetLedgerId(Guid ledgerId)
    {
        LedgerId = ledgerId;
        return this;
    }

    internal TransactionTag SetName(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        Name = name.Trim();
        return this;
    }

    internal TransactionTag SetIsTaxDeductible(bool isTaxDeductible)
    {
        IsTaxDeductible = isTaxDeductible;
        return this;
    }

    internal bool HasChanges(TransactionTag input) =>
        Name != input.Name
        || IsTaxDeductible != input.IsTaxDeductible;
}