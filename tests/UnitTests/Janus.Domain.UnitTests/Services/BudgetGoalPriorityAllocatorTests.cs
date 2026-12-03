using Janus.Domain.Models.Core.Services;

namespace Janus.Domain.UnitTests.Services;

public sealed class BudgetGoalPriorityAllocatorTests
{
    private static readonly Guid GoalA = Guid.Parse("11111111-1111-1111-1111-111111111101");
    private static readonly Guid GoalB = Guid.Parse("11111111-1111-1111-1111-111111111102");
    private static readonly Guid GoalC = Guid.Parse("11111111-1111-1111-1111-111111111103");

    /// <summary>
    /// Worked example (BUD-09): pool 1_000_000 IRR across three goals by priority.
    /// </summary>
    [Fact]
    public void Allocate_priority_order_distributes_pool()
    {
        var needs = new[]
        {
            new BudgetGoalPriorityAllocator.GoalFundingNeed(GoalA, Priority: 1, SortOrder: 0, RemainingToTarget: 600_000m, MonthlyContributionCap: null),
            new BudgetGoalPriorityAllocator.GoalFundingNeed(GoalB, Priority: 2, SortOrder: 0, RemainingToTarget: 500_000m, MonthlyContributionCap: null),
            new BudgetGoalPriorityAllocator.GoalFundingNeed(GoalC, Priority: 3, SortOrder: 0, RemainingToTarget: 100_000m, MonthlyContributionCap: null),
        };

        var result = BudgetGoalPriorityAllocator.Allocate(1_000_000m, needs).ToDictionary(r => r.GoalId, r => r.AssignedAmount);

        Assert.Equal(600_000m, result[GoalA]);
        Assert.Equal(400_000m, result[GoalB]);
        Assert.Equal(0m, result[GoalC]);
    }

    /// <summary>
    /// Tie-break by sort order, then goal id when priority matches.
    /// </summary>
    [Fact]
    public void Allocate_same_priority_uses_sort_then_id()
    {
        var needs = new[]
        {
            new BudgetGoalPriorityAllocator.GoalFundingNeed(GoalB, Priority: 1, SortOrder: 1, RemainingToTarget: 300_000m, MonthlyContributionCap: null),
            new BudgetGoalPriorityAllocator.GoalFundingNeed(GoalA, Priority: 1, SortOrder: 0, RemainingToTarget: 300_000m, MonthlyContributionCap: null),
        };

        var result = BudgetGoalPriorityAllocator.Allocate(400_000m, needs).ToDictionary(r => r.GoalId, r => r.AssignedAmount);

        Assert.Equal(300_000m, result[GoalA]);
        Assert.Equal(100_000m, result[GoalB]);
    }

    [Fact]
    public void Allocate_respects_monthly_cap()
    {
        var needs = new[]
        {
            new BudgetGoalPriorityAllocator.GoalFundingNeed(GoalA, 1, 0, 1_000_000m, 250_000m),
        };

        var result = BudgetGoalPriorityAllocator.Allocate(900_000m, needs).Single();
        Assert.Equal(250_000m, result.AssignedAmount);
    }
}