using Common.Domain.Core;
using Common.Domain.Events;
using Janus.Domain.Models.Core.Abstractions;
using Janus.Domain.Models.Core.Aggregate.BudgetMonthLocks.Events;

namespace Janus.Domain.Models.Core.Aggregate.BudgetMonthLocks;

/// <summary>
/// Immutable audit row for an unlock action (PLT-03).
/// </summary>
public sealed class BudgetMonthUnlockAudit : AggregateRoot<Guid>, ILedgerScoped
{
    /// <summary>EF Core materialization only.</summary>
    private BudgetMonthUnlockAudit()
    {
        Reason = null!;
    }

    private BudgetMonthUnlockAudit(Guid id, ulong? createdBy) : base(id, createdBy)
    {
        Reason = null!;
    }

    /// <inheritdoc />
    public Guid LedgerId { get; private set; }

    /// <summary>Parent lock aggregate.</summary>
    public Guid BudgetMonthLockId { get; private set; }

    /// <summary>Budget period that was unlocked.</summary>
    public Guid BudgetPeriodId { get; private set; }

    /// <summary>Operator-provided justification.</summary>
    public string Reason { get; private set; }

    /// <summary>When unlock took effect (UTC).</summary>
    public DateTimeOffset UnlockedAtUtc { get; private set; }

    /// <summary>Records an unlock audit entry.</summary>
    public static BudgetMonthUnlockAudit Create(
        Guid id,
        Guid ledgerId,
        Guid budgetMonthLockId,
        Guid budgetPeriodId,
        string reason,
        DateTimeOffset unlockedAtUtc,
        ulong? createdBy = null,
        DateTimeOffset occurredAtUtc = default)
    {
        var at = DomainEventTiming.Resolve(occurredAtUtc);

        var audit = new BudgetMonthUnlockAudit(id, createdBy)
            .SetLedgerId(ledgerId)
            .SetBudgetMonthLockId(budgetMonthLockId)
            .SetBudgetPeriodId(budgetPeriodId)
            .SetReason(reason)
            .SetUnlockedAtUtc(unlockedAtUtc);

        audit.RaiseDomainEvent(new BudgetMonthUnlockAuditCreatedEvent(ledgerId, audit.Id, at));
        return audit;
    }

    internal BudgetMonthUnlockAudit SetLedgerId(Guid ledgerId)
    {
        LedgerId = ledgerId;
        return this;
    }

    internal BudgetMonthUnlockAudit SetBudgetMonthLockId(Guid budgetMonthLockId)
    {
        BudgetMonthLockId = budgetMonthLockId;
        return this;
    }

    internal BudgetMonthUnlockAudit SetBudgetPeriodId(Guid budgetPeriodId)
    {
        BudgetPeriodId = budgetPeriodId;
        return this;
    }

    internal BudgetMonthUnlockAudit SetReason(string reason)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(reason);
        Reason = reason.Trim();
        return this;
    }

    internal BudgetMonthUnlockAudit SetUnlockedAtUtc(DateTimeOffset unlockedAtUtc)
    {
        UnlockedAtUtc = unlockedAtUtc;
        return this;
    }
}