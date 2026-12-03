using Janus.Domain.Models.Core.Aggregate.BudgetMonthLocks;
using Janus.Domain.Models.Core.Aggregate.BudgetPeriods;

namespace Janus.Domain.Models.Core.Services;

/// <summary>
/// Pure rules for rejecting postings in locked budget periods (PLT-03).
/// </summary>
public static class MonthLockPostingPolicy
{
    /// <summary>
    /// Throws when the occurred date falls in a locked period.
    /// </summary>
    public static void EnsureAllowsPosting(BudgetPeriod? period, BudgetMonthLock? monthLock, DateOnly occurredOn)
    {
        if (period is null || monthLock is null)
            return;

        if (!period.Contains(occurredOn))
            return;

        if (monthLock.BlocksPostings)
            throw new InvalidOperationException("Budget period is locked; postings dated inside the period are not allowed.");
    }
}