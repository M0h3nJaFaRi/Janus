using Common.Domain.Core;
using Janus.Domain.Models.Core.Abstractions;

namespace Janus.Domain.Models.Core.Aggregate.BudgetMonthLocks;

/// <summary>
/// Immutable audit row for an unlock action (PLT-03).
/// </summary>
public sealed class BudgetMonthUnlockAudit : AggregateRoot<Guid>, ILedgerScoped
{
    private BudgetMonthUnlockAudit() { }

    /// <inheritdoc />
    public Guid LedgerId { get; private set; }

    /// <summary>Parent lock aggregate.</summary>
    public Guid BudgetMonthLockId { get; private set; }

    /// <summary>Budget period that was unlocked.</summary>
    public Guid BudgetPeriodId { get; private set; }

    /// <summary>Operator-provided justification.</summary>
    public string Reason { get; private set; } = null!;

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
        ulong? createdBy = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(reason);

        return new BudgetMonthUnlockAudit(id, createdBy)
        {
            LedgerId = ledgerId,
            BudgetMonthLockId = budgetMonthLockId,
            BudgetPeriodId = budgetPeriodId,
            Reason = reason.Trim(),
            UnlockedAtUtc = unlockedAtUtc,
        };
    }

    private BudgetMonthUnlockAudit(Guid id, ulong? createdBy) : base(id, createdBy) { }
}