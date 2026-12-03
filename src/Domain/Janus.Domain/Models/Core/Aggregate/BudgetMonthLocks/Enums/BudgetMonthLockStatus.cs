namespace Janus.Domain.Models.Core.Aggregate.BudgetMonthLocks.Enums;

/// <summary>PLT-03 lock state for a budget period.</summary>
public enum BudgetMonthLockStatus : byte
{
    /// <summary>Postings dated in the period are allowed.</summary>
    Open = 0,

    /// <summary>Postings dated in the period are rejected.</summary>
    Locked = 1,
}