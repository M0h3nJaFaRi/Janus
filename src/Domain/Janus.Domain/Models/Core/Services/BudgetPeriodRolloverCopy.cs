using Janus.Domain.Models.Core.Aggregate.BudgetPeriods.Enums;

namespace Janus.Domain.Models.Core.Services;

/// <summary>
/// Helpers when copying a budget period with category rollover (BUD-07).
/// </summary>
public static class BudgetPeriodRolloverCopy
{
    /// <summary>
    /// Computes <c>rollover_carry_in</c> for the next period from prior-period numbers.
    /// </summary>
    public static decimal ComputeNextRolloverCarryIn(
        decimal plannedAmount,
        decimal rolloverCarryIn,
        decimal activityAmount,
        BudgetRolloverPolicy policy)
    {
        var remaining = plannedAmount + rolloverCarryIn - activityAmount;
        return BudgetRolloverCalculator.ComputeCarry(remaining, policy);
    }
}