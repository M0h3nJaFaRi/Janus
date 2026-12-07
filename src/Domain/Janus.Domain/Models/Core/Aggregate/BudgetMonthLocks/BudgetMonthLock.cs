using Common.Domain.Core;
using Common.Domain.Events;
using Janus.Domain.Models.Core.Abstractions;
using Janus.Domain.Models.Core.Aggregate.BudgetMonthLocks.Enums;
using Janus.Domain.Models.Core.Aggregate.BudgetMonthLocks.Events;

namespace Janus.Domain.Models.Core.Aggregate.BudgetMonthLocks;

/// <summary>
/// Month-close lock for a single budget period (PLT-03).
/// </summary>
public sealed class BudgetMonthLock : AggregateRoot<Guid>, ILedgerScoped
{
    /// <summary>EF Core materialization only.</summary>
    private BudgetMonthLock() { }

    private BudgetMonthLock(Guid id, ulong? createdBy) : base(id, createdBy) { }

    /// <inheritdoc />
    public Guid LedgerId { get; private set; }

    /// <summary>Locked budget period.</summary>
    public Guid BudgetPeriodId { get; private set; }

    /// <summary>Current lock state.</summary>
    public BudgetMonthLockStatus Status { get; private set; }

    /// <summary>When the period was last locked (UTC).</summary>
    public DateTimeOffset? LockedAtUtc { get; private set; }

    /// <summary>When the period was last unlocked after a lock (UTC).</summary>
    public DateTimeOffset? UnlockedAtUtc { get; private set; }

    /// <summary>
    /// Creates an open lock row for a budget period.
    /// </summary>
    public static BudgetMonthLock CreateOpen(
        Guid id,
        Guid ledgerId,
        Guid budgetPeriodId,
        ulong? createdBy = null,
        DateTimeOffset occurredAtUtc = default)
    {
        var at = DomainEventTiming.Resolve(occurredAtUtc);

        var row = new BudgetMonthLock(id, createdBy)
            .SetLedgerId(ledgerId)
            .SetBudgetPeriodId(budgetPeriodId)
            .SetStatus(BudgetMonthLockStatus.Open);

        row.RaiseDomainEvent(new BudgetMonthLockCreatedEvent(ledgerId, row.Id, budgetPeriodId, at));
        return row;
    }

    /// <summary>Closes the period to new postings dated inside its bounds.</summary>
    public void Lock(ulong? lockedBy = null, DateTimeOffset occurredAtUtc = default)
    {
        if (Status == BudgetMonthLockStatus.Locked)
            throw new InvalidOperationException("Budget period is already locked.");

        var at = DomainEventTiming.Resolve(occurredAtUtc);
        SetStatus(BudgetMonthLockStatus.Locked);
        SetLockedAtUtc(at);
        SetUnlockedAtUtc(null);
        Touch(lockedBy);

        RaiseDomainEvent(new BudgetMonthLockedEvent(LedgerId, Id, BudgetPeriodId, at));
    }

    /// <summary>Reopens the period after an audited unlock (postings allowed again).</summary>
    public void Unlock(string reason, ulong? unlockedBy = null, DateTimeOffset occurredAtUtc = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(reason);

        if (Status != BudgetMonthLockStatus.Locked)
            throw new InvalidOperationException("Budget period is not locked.");

        var at = DomainEventTiming.Resolve(occurredAtUtc);
        SetStatus(BudgetMonthLockStatus.Open);
        SetUnlockedAtUtc(at);
        Touch(unlockedBy);

        RaiseDomainEvent(new BudgetMonthUnlockedEvent(LedgerId, Id, BudgetPeriodId, reason.Trim(), at));
    }

    /// <summary>Whether postings dated in the period should be rejected.</summary>
    public bool BlocksPostings => Status == BudgetMonthLockStatus.Locked;

    internal BudgetMonthLock SetLedgerId(Guid ledgerId)
    {
        LedgerId = ledgerId;
        return this;
    }

    internal BudgetMonthLock SetBudgetPeriodId(Guid budgetPeriodId)
    {
        BudgetPeriodId = budgetPeriodId;
        return this;
    }

    internal BudgetMonthLock SetStatus(BudgetMonthLockStatus status)
    {
        Status = status;
        return this;
    }

    internal BudgetMonthLock SetLockedAtUtc(DateTimeOffset? lockedAtUtc)
    {
        LockedAtUtc = lockedAtUtc;
        return this;
    }

    internal BudgetMonthLock SetUnlockedAtUtc(DateTimeOffset? unlockedAtUtc)
    {
        UnlockedAtUtc = unlockedAtUtc;
        return this;
    }
}