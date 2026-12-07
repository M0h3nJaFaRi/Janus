using Common.Domain.Collections;
using Common.Domain.Core;
using Common.Domain.Events;
using Janus.Domain.Models.Core.Abstractions;
using Janus.Domain.Models.Core.Aggregate.JournalEntries.Entities;
using Janus.Domain.Models.Core.Aggregate.JournalEntries.Enums;
using Janus.Domain.Models.Core.Aggregate.JournalEntries.Events;

namespace Janus.Domain.Models.Core.Aggregate.JournalEntries;

/// <summary>
/// Double-entry journal aggregate (LED-08). Posted entries are immutable; corrections use reversals.
/// </summary>
public sealed class JournalEntry : AggregateRoot<Guid>, ILedgerScoped
{
    private readonly DomainCollection<JournalLine> _lines;

    /// <summary>
    /// Ledger that owns this entry.
    /// </summary>
    public Guid LedgerId { get; private set; }

    /// <summary>
    /// Draft or posted lifecycle.
    /// </summary>
    public JournalEntryStatus Status { get; private set; }

    /// <summary>
    /// Civil business date of the economic event.
    /// </summary>
    public DateOnly OccurredOn { get; private set; }

    /// <summary>
    /// UTC instant when the entry was posted; null while draft.
    /// </summary>
    public DateTimeOffset? PostedAt { get; private set; }

    /// <summary>
    /// Optional header memo.
    /// </summary>
    public string? Memo { get; private set; }

    /// <summary>
    /// When set, this posted entry reverses the referenced entry.
    /// </summary>
    public Guid? ReversesEntryId { get; private set; }

    /// <summary>
    /// Lines belonging to this entry.
    /// </summary>
    public IReadOnlyList<JournalLine> Lines => _lines;

    private JournalEntry()
    {
        _lines = new DomainCollection<JournalLine>();
    }

    /// <summary>
    /// Creates a new draft journal entry.
    /// </summary>
    public static JournalEntry CreateDraft(
        Guid id,
        Guid ledgerId,
        DateOnly occurredOn,
        string? memo = null,
        ulong? createdBy = null,
        DateTimeOffset occurredAtUtc = default)
    {
        var at = DomainEventTiming.Resolve(occurredAtUtc);

        var entry = new JournalEntry(id, createdBy)
        {
            LedgerId = ledgerId,
            Status = JournalEntryStatus.Draft,
            OccurredOn = occurredOn,
            Memo = string.IsNullOrWhiteSpace(memo) ? null : memo.Trim(),
        };

        entry.RaiseDomainEvent(new JournalEntryCreatedEvent(ledgerId, entry.Id, at));
        return entry;
    }

    /// <summary>
    /// Adds a line while the entry is still a draft.
    /// </summary>
    public JournalLine AddLine(
        Guid lineId,
        ulong accountId,
        decimal signedAmount,
        string currencyCode,
        decimal? functionalAmount = null,
        decimal? exchangeRate = null,
        string? memo = null,
        ulong? createdBy = null,
        DateTimeOffset occurredAtUtc = default)
    {
        EnsureDraft();

        var line = JournalLine.Create(
            lineId,
            LedgerId,
            Id,
            accountId,
            signedAmount,
            currencyCode,
            functionalAmount,
            exchangeRate,
            memo,
            createdBy,
            occurredAtUtc);

        _lines.Add(line);
        foreach (var ev in line.CollectAndClearDomainEvents())
            RaiseDomainEvent(ev);

        RaiseDomainEvent(new JournalEntryEditedEvent(LedgerId, Id, DomainEventTiming.Resolve(occurredAtUtc)));
        return line;
    }

    /// <summary>
    /// Posts the entry after balance validation. The entry becomes immutable.
    /// </summary>
    public void Post(ulong? postedBy = null, DateTimeOffset postedAtUtc = default)
    {
        EnsureDraft();

        JournalEntryBalance.EnsurePostedBalance(_lines.ToList());

        var at = DomainEventTiming.Resolve(postedAtUtc);
        Status = JournalEntryStatus.Posted;
        PostedAt = at;
        Touch(postedBy);

        RaiseDomainEvent(new JournalEntryEditedEvent(LedgerId, Id, at));
    }

    /// <summary>
    /// Soft-deletes a draft entry. Posted entries cannot be deleted.
    /// </summary>
    public void DeleteDraft(ulong? deletedBy = null, DateTimeOffset occurredAtUtc = default)
    {
        EnsureDraft();

        var at = DomainEventTiming.Resolve(occurredAtUtc);
        foreach (var line in _lines)
        {
            line.Delete(deletedBy, at);
            foreach (var ev in line.CollectAndClearDomainEvents())
                RaiseDomainEvent(ev);
        }

        MarkAsRemoved(deletedBy);
        RaiseDomainEvent(new JournalEntryDeletedEvent(LedgerId, Id, at));
    }

    /// <summary>
    /// Builds a new posted reversal entry that negates all lines of this posted entry.
    /// The original entry and its lines are not modified.
    /// </summary>
    /// <param name="reversalEntryId">Identifier for the new reversal entry.</param>
    /// <param name="occurredOn">Business date of the reversal.</param>
    /// <param name="lineIdSeed">Function that supplies a new line id per source line (caller owns id generation).</param>
    /// <param name="createdBy">Actor when known.</param>
    /// <param name="occurredAtUtc">Event timestamps.</param>
    /// <returns>A draft reversal entry that must be posted separately or via <see cref="PostReversal"/>.</returns>
    public JournalEntry CreateReversalDraft(
        Guid reversalEntryId,
        DateOnly occurredOn,
        Func<int, Guid> lineIdSeed,
        ulong? createdBy = null,
        DateTimeOffset occurredAtUtc = default)
    {
        if (Status != JournalEntryStatus.Posted)
            throw new InvalidOperationException("Only posted entries can be reversed.");

        var at = DomainEventTiming.Resolve(occurredAtUtc);

        var reversal = new JournalEntry(reversalEntryId, createdBy)
        {
            LedgerId = LedgerId,
            Status = JournalEntryStatus.Draft,
            OccurredOn = occurredOn,
            ReversesEntryId = Id,
            Memo = $"Reversal of {Id}",
        };

        reversal.RaiseDomainEvent(new JournalEntryCreatedEvent(LedgerId, reversal.Id, at));

        var index = 0;
        foreach (var sourceLine in _lines)
        {
            var reversalLine = JournalLine.CreateReversalLine(
                lineIdSeed(index),
                sourceLine,
                reversal.Id,
                createdBy,
                occurredAtUtc);
            reversal._lines.Add(reversalLine);
            foreach (var ev in reversalLine.CollectAndClearDomainEvents())
                reversal.RaiseDomainEvent(ev);
            index++;
        }

        return reversal;
    }

    /// <summary>
    /// Creates, posts, and returns a reversal entry in one step.
    /// </summary>
    public JournalEntry PostReversal(
        Guid reversalEntryId,
        DateOnly occurredOn,
        Func<int, Guid> lineIdSeed,
        ulong? postedBy = null,
        DateTimeOffset postedAtUtc = default)
    {
        var reversal = CreateReversalDraft(reversalEntryId, occurredOn, lineIdSeed, postedBy, postedAtUtc);
        reversal.Post(postedBy, postedAtUtc);
        return reversal;
    }

    private void EnsureDraft()
    {
        if (Status != JournalEntryStatus.Draft)
            throw new InvalidOperationException("Posted journal entries are immutable.");
    }

    private JournalEntry(Guid id, ulong? createdBy) : base(id, createdBy)
    {
        _lines = new DomainCollection<JournalLine>();
    }
}