namespace Janus.Domain.Models.Core.Services;

/// <summary>
/// Deterministic priority-based pool distribution across savings goals (BUD-09).
/// </summary>
public static class BudgetGoalPriorityAllocator
{
    /// <summary>
    /// One row of funding need for allocation.
    /// </summary>
    public sealed record GoalFundingNeed(
        Guid GoalId,
        int Priority,
        int SortOrder,
        decimal RemainingToTarget,
        decimal? MonthlyContributionCap);

    /// <summary>
    /// Assigned amount per goal for the pool.
    /// </summary>
    public sealed record GoalAllocationResult(Guid GoalId, decimal AssignedAmount);

    /// <summary>
    /// Allocates <paramref name="poolAmount"/> across needs in priority order.
    /// Tie-break: lower <see cref="GoalFundingNeed.Priority"/>, then lower sort order, then goal id.
    /// </summary>
    public static IReadOnlyList<GoalAllocationResult> Allocate(decimal poolAmount, IReadOnlyList<GoalFundingNeed> needs)
    {
        if (poolAmount < 0m)
            throw new ArgumentOutOfRangeException(nameof(poolAmount));

        if (needs.Count == 0)
            return [];

        var ordered = needs
            .OrderBy(n => n.Priority)
            .ThenBy(n => n.SortOrder)
            .ThenBy(n => n.GoalId)
            .ToArray();

        var poolLeft = poolAmount;
        var results = new List<GoalAllocationResult>(ordered.Length);

        foreach (var need in ordered)
        {
            if (poolLeft <= 0m)
            {
                results.Add(new GoalAllocationResult(need.GoalId, 0m));
                continue;
            }

            var remaining = need.RemainingToTarget < 0m ? 0m : need.RemainingToTarget;
            var cap = need.MonthlyContributionCap is decimal monthlyCap && monthlyCap >= 0m
                ? Math.Min(remaining, monthlyCap)
                : remaining;

            var assign = Math.Min(poolLeft, cap);
            poolLeft -= assign;
            results.Add(new GoalAllocationResult(need.GoalId, assign));
        }

        return results;
    }
}