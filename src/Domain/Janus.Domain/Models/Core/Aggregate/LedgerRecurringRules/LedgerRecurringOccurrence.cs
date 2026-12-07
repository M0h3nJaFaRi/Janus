using Common.Domain.Core;
using Common.Domain.Events;
using Janus.Domain.Models.Core.Abstractions;
using Janus.Domain.Models.Core.Aggregate.LedgerRecurringRules.Enums;
using Janus.Domain.Models.Core.Aggregate.LedgerRecurringRules.Events;

namespace Janus.Domain.Models.Core.Aggregate.LedgerRecurringRules;

/// <summary>Scheduled instance of a recurring rule.</summary>
public sealed class LedgerRecurringOccurrence : AggregateRoot<Guid>, ILedgerScoped
{
    private LedgerRecurringOccurrence() { }

    /// <inheritdoc />
    public Guid LedgerId { get; private set; }

    /// <summary>Parent recurring rule.</summary>
    public Guid RuleId { get; private set; }

    /// <summary>Canonical scheduled civil date.</summary>
    public DateOnly ScheduledOn { get; private set; }

    /// <summary>Materialization status.</summary>
    public LedgerRecurringOccurrenceStatus Status { get; private set; }

    /// <summary>Posted ledger transaction when materialized.</summary>
    public Guid? LedgerTransactionId { get; private set; }

    /// <summary>User override for amount before posting.</summary>
    public decimal? AmountOverride { get; private set; }

    /// <summary>User override for business date before posting.</summary>
    public DateOnly? OccurredOnOverride { get; private set; }

    /// <summary>User override memo before posting.</summary>
    public string? MemoOverride { get; private set; }

    /// <summary>
    /// Creates a pending occurrence for a scheduled date.
    /// </summary>
    public static LedgerRecurringOccurrence CreatePending(
        Guid id,
        Guid ledgerId,
        Guid ruleId,
        DateOnly scheduledOn,
        ulong? createdBy = null,
        DateTimeOffset occurredAtUtc = default)
    {
        var at = DomainEventTiming.Resolve(occurredAtUtc);
        var occurrence = new LedgerRecurringOccurrence(id, createdBy)
        {
            LedgerId = ledgerId,
            RuleId = ruleId,
            ScheduledOn = scheduledOn,
            Status = LedgerRecurringOccurrenceStatus.Pending,
        };

        occurrence.RaiseDomainEvent(new LedgerRecurringOccurrenceCreatedEvent(ledgerId, id, ruleId, scheduledOn, at));
        return occurrence;
    }

    /// <summary>Applies user overrides while still pending.</summary>
    public void ApplyOverrides(
        decimal? amountOverride,
        DateOnly? occurredOnOverride,
        string? memoOverride,
        ulong? modifiedBy = null,
        DateTimeOffset occurredAtUtc = default)
    {
        if (Status != LedgerRecurringOccurrenceStatus.Pending)
            throw new InvalidOperationException("Only pending occurrences can be edited.");

        if (amountOverride is <= 0m)
            throw new ArgumentOutOfRangeException(nameof(amountOverride));

        var trimmedMemo = string.IsNullOrWhiteSpace(memoOverride) ? null : memoOverride.Trim();
        if (AmountOverride == amountOverride && OccurredOnOverride == occurredOnOverride && MemoOverride == trimmedMemo)
            return;

        AmountOverride = amountOverride;
        OccurredOnOverride = occurredOnOverride;
        MemoOverride = trimmedMemo;
        Touch(modifiedBy);

        RaiseDomainEvent(new LedgerRecurringOccurrenceEditedEvent(LedgerId, Id, DomainEventTiming.Resolve(occurredAtUtc)));
    }

    /// <summary>Marks the occurrence skipped by the user.</summary>
    public void Skip(ulong? modifiedBy = null, DateTimeOffset occurredAtUtc = default)
    {
        if (Status == LedgerRecurringOccurrenceStatus.Posted)
            throw new InvalidOperationException("Posted occurrences cannot be skipped.");

        if (Status == LedgerRecurringOccurrenceStatus.Skipped)
            return;

        Status = LedgerRecurringOccurrenceStatus.Skipped;
        Touch(modifiedBy);
        RaiseDomainEvent(new LedgerRecurringOccurrenceEditedEvent(LedgerId, Id, DomainEventTiming.Resolve(occurredAtUtc)));
    }

    /// <summary>Marks the occurrence posted and links the ledger transaction.</summary>
    public void MarkPosted(Guid ledgerTransactionId, ulong? modifiedBy = null, DateTimeOffset occurredAtUtc = default)
    {
        if (Status == LedgerRecurringOccurrenceStatus.Skipped)
            throw new InvalidOperationException("Skipped occurrences cannot be posted.");

        Status = LedgerRecurringOccurrenceStatus.Posted;
        LedgerTransactionId = ledgerTransactionId;
        Touch(modifiedBy);
        RaiseDomainEvent(new LedgerRecurringOccurrenceEditedEvent(LedgerId, Id, DomainEventTiming.Resolve(occurredAtUtc)));
    }

    /// <summary>Soft-deletes the occurrence.</summary>
    public void Delete(ulong? deletedBy = null, DateTimeOffset occurredAtUtc = default)
    {
        MarkAsRemoved(deletedBy);
        RaiseDomainEvent(new LedgerRecurringOccurrenceDeletedEvent(LedgerId, Id, DomainEventTiming.Resolve(occurredAtUtc)));
    }

    /// <summary>Effective posting amount.</summary>
    public decimal ResolveAmount(decimal templateAmount) => AmountOverride ?? templateAmount;

    /// <summary>Effective business date.</summary>
    public DateOnly ResolveOccurredOn() => OccurredOnOverride ?? ScheduledOn;

    /// <summary>Effective memo.</summary>
    public string? ResolveMemo(string? templateMemo) => MemoOverride ?? templateMemo;

    private LedgerRecurringOccurrence(Guid id, ulong? createdBy) : base(id, createdBy) { }
}