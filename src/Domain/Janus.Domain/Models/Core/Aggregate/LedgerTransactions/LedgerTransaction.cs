using Common.Domain.Collections;
using Common.Domain.Core;
using Common.Domain.Events;
using Janus.Domain.Models.Core.Abstractions;
using Janus.Domain.Models.Core.Aggregate.LedgerTransactions.Enums;
using Janus.Domain.Models.Core.Aggregate.LedgerTransactions.Events;

namespace Janus.Domain.Models.Core.Aggregate.LedgerTransactions;

/// <summary>
/// Facade over a posted journal entry for day-to-day income, expense, and transfer (LED-02, LED-03).
/// </summary>
public sealed class LedgerTransaction : AggregateRoot<Guid>, ILedgerScoped
{
    private readonly DomainCollection<LedgerTransactionCategorySplit> _categorySplits;
    private readonly DomainCollection<LedgerTransactionTagLink> _tagLinks;

    private LedgerTransaction()
    {
        _categorySplits = new DomainCollection<LedgerTransactionCategorySplit>();
        _tagLinks = new DomainCollection<LedgerTransactionTagLink>();
        CurrencyCode = null!;
    }

    /// <inheritdoc />
    public Guid LedgerId { get; private set; }

    /// <summary>Income, expense, or transfer.</summary>
    public LedgerTransactionKind Kind { get; private set; }

    /// <summary>Underlying double-entry journal entry (immutable once posted).</summary>
    public Guid JournalEntryId { get; private set; }

    /// <summary>Business date (Jalali calendar is a presentation concern; stored as civil <see cref="DateOnly"/>).</summary>
    public DateOnly OccurredOn { get; private set; }

    /// <summary>Positive user-facing amount in <see cref="CurrencyCode"/>.</summary>
    public decimal Amount { get; private set; }

    /// <summary>ISO 4217 code for <see cref="Amount"/>.</summary>
    public string CurrencyCode { get; private set; }

    /// <summary>Liquid asset account (destination for income, source for expense, source for transfer).</summary>
    public ulong PrimaryAccountId { get; private set; }

    /// <summary>Income/expense account or transfer destination.</summary>
    public ulong CounterAccountId { get; private set; }

    /// <summary>Optional user memo.</summary>
    public string? Memo { get; private set; }

    /// <summary>Optional project/trip/event link (PRJ-01).</summary>
    public Guid? ProjectId { get; private set; }

    /// <summary>Category allocation lines.</summary>
    public IReadOnlyList<LedgerTransactionCategorySplit> CategorySplits => _categorySplits;

    /// <summary>Tag associations.</summary>
    public IReadOnlyList<LedgerTransactionTagLink> TagLinks => _tagLinks;

    /// <summary>
    /// Creates a facade row after journal posting (factory does not post; caller supplies ids).
    /// </summary>
    public static LedgerTransaction Create(
        Guid id,
        Guid ledgerId,
        LedgerTransactionKind kind,
        Guid journalEntryId,
        DateOnly occurredOn,
        decimal amount,
        string currencyCode,
        ulong primaryAccountId,
        ulong counterAccountId,
        string? memo,
        ulong? createdBy = null,
        DateTimeOffset occurredAtUtc = default)
    {
        if (amount <= 0m)
            throw new ArgumentOutOfRangeException(nameof(amount), "Amount must be positive.");

        ArgumentException.ThrowIfNullOrWhiteSpace(currencyCode);

        var at = DomainEventTiming.Resolve(occurredAtUtc);

        var transaction = new LedgerTransaction(id, createdBy)
        {
            LedgerId = ledgerId,
            Kind = kind,
            JournalEntryId = journalEntryId,
            OccurredOn = occurredOn,
            Amount = amount,
            CurrencyCode = currencyCode.Trim().ToUpperInvariant(),
            PrimaryAccountId = primaryAccountId,
            CounterAccountId = counterAccountId,
            Memo = string.IsNullOrWhiteSpace(memo) ? null : memo.Trim(),
        };

        transaction.RaiseDomainEvent(new LedgerTransactionCreatedEvent(ledgerId, id, at));
        return transaction;
    }

    /// <summary>
    /// Updates user memo without touching journal posting (LED-14 / LED-15).
    /// </summary>
    /// <summary>Assigns or clears the project link without changing journal posting.</summary>
    public void AssignProject(Guid? projectId, ulong? modifiedBy = null, DateTimeOffset occurredAtUtc = default)
    {
        if (ProjectId == projectId)
            return;

        ProjectId = projectId;
        Touch(modifiedBy);
        RaiseDomainEvent(new LedgerTransactionEditedEvent(LedgerId, Id, DomainEventTiming.Resolve(occurredAtUtc)));
    }

    public void UpdateMemo(string? memo, ulong? modifiedBy = null, DateTimeOffset occurredAtUtc = default)
    {
        var trimmed = string.IsNullOrWhiteSpace(memo) ? null : memo.Trim();
        if (string.Equals(Memo, trimmed, StringComparison.Ordinal))
            return;

        Memo = trimmed;
        Touch(modifiedBy);
        RaiseDomainEvent(new LedgerTransactionEditedEvent(LedgerId, Id, DomainEventTiming.Resolve(occurredAtUtc)));
    }

    /// <summary>
    /// Replaces category splits and tag links (LED-04, LED-06).
    /// </summary>
    public void ReplaceClassification(
        IReadOnlyList<LedgerTransactionCategorySplit> splits,
        IReadOnlyList<LedgerTransactionTagLink> tagLinks,
        ulong? modifiedBy = null,
        DateTimeOffset occurredAtUtc = default)
    {
        ArgumentNullException.ThrowIfNull(splits);
        ArgumentNullException.ThrowIfNull(tagLinks);

        ReplaceCategorySplits(splits, modifiedBy, occurredAtUtc, raiseEdited: false);
        ReplaceTagLinks(tagLinks, modifiedBy, occurredAtUtc, raiseEdited: false);

        Touch(modifiedBy);
        RaiseDomainEvent(new LedgerTransactionEditedEvent(LedgerId, Id, DomainEventTiming.Resolve(occurredAtUtc)));
    }

    /// <summary>
    /// Replaces category splits while leaving tag links unchanged.
    /// </summary>
    public void ReplaceCategorySplits(
        IReadOnlyList<LedgerTransactionCategorySplit> splits,
        ulong? modifiedBy = null,
        DateTimeOffset occurredAtUtc = default)
        => ReplaceCategorySplits(splits, modifiedBy, occurredAtUtc, raiseEdited: true);

    /// <summary>
    /// Replaces tag links while leaving category splits unchanged.
    /// </summary>
    public void ReplaceTagLinks(
        IReadOnlyList<LedgerTransactionTagLink> tagLinks,
        ulong? modifiedBy = null,
        DateTimeOffset occurredAtUtc = default)
        => ReplaceTagLinks(tagLinks, modifiedBy, occurredAtUtc, raiseEdited: true);

    private void ReplaceCategorySplits(
        IReadOnlyList<LedgerTransactionCategorySplit> splits,
        ulong? modifiedBy,
        DateTimeOffset occurredAtUtc,
        bool raiseEdited)
    {
        ArgumentNullException.ThrowIfNull(splits);
        var at = DomainEventTiming.Resolve(occurredAtUtc);

        foreach (var existing in _categorySplits.ToList())
        {
            existing.Delete(modifiedBy, at);
            PromoteChildEvents(existing);
        }

        _categorySplits.Clear();

        foreach (var split in splits)
            _categorySplits.Add(split);

        foreach (var split in splits)
            PromoteChildEvents(split);

        if (raiseEdited)
        {
            Touch(modifiedBy);
            RaiseDomainEvent(new LedgerTransactionEditedEvent(LedgerId, Id, at));
        }
    }

    private void ReplaceTagLinks(
        IReadOnlyList<LedgerTransactionTagLink> tagLinks,
        ulong? modifiedBy,
        DateTimeOffset occurredAtUtc,
        bool raiseEdited)
    {
        ArgumentNullException.ThrowIfNull(tagLinks);
        var at = DomainEventTiming.Resolve(occurredAtUtc);

        foreach (var existing in _tagLinks.ToList())
        {
            existing.Delete(modifiedBy, at);
            PromoteChildEvents(existing);
        }

        _tagLinks.Clear();

        foreach (var link in tagLinks)
            _tagLinks.Add(link);

        foreach (var link in tagLinks)
            PromoteChildEvents(link);

        if (raiseEdited)
        {
            Touch(modifiedBy);
            RaiseDomainEvent(new LedgerTransactionEditedEvent(LedgerId, Id, at));
        }
    }

    /// <summary>
    /// Soft-deletes the facade and child classification rows.
    /// </summary>
    public void Delete(ulong? deletedBy = null, DateTimeOffset occurredAtUtc = default)
    {
        var at = DomainEventTiming.Resolve(occurredAtUtc);

        foreach (var split in _categorySplits)
        {
            split.Delete(deletedBy, at);
            PromoteChildEvents(split);
        }

        foreach (var link in _tagLinks)
        {
            link.Delete(deletedBy, at);
            PromoteChildEvents(link);
        }

        MarkAsRemoved(deletedBy);
        RaiseDomainEvent(new LedgerTransactionDeletedEvent(LedgerId, Id, at));
    }

    private void PromoteChildEvents(LedgerTransactionCategorySplit split)
    {
        foreach (var ev in split.CollectAndClearDomainEvents())
            RaiseDomainEvent(ev);
    }

    private void PromoteChildEvents(LedgerTransactionTagLink link)
    {
        foreach (var ev in link.CollectAndClearDomainEvents())
            RaiseDomainEvent(ev);
    }

    private LedgerTransaction(Guid id, ulong? createdBy) : base(id, createdBy)
    {
        _categorySplits = new DomainCollection<LedgerTransactionCategorySplit>();
        _tagLinks = new DomainCollection<LedgerTransactionTagLink>();
        CurrencyCode = null!;
    }
}