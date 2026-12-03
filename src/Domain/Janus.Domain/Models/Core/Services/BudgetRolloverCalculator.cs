using Janus.Domain.Models.Core.Aggregate.BudgetPeriods.Enums;

namespace Janus.Domain.Models.Core.Services;

/// <summary>
/// Pure rollover carry from a signed period remaining balance (ADR 0009).
/// </summary>
public static class BudgetRolloverCalculator
{
    /// <summary>
    /// Computes carry amount applied at the start of the next period.
    /// </summary>
    /// <param name="signedRemaining">Planned + prior carry − activity at period end.</param>
    /// <param name="policy">Per-category rollover policy.</param>
    public static decimal ComputeCarry(decimal signedRemaining, BudgetRolloverPolicy policy) =>
        policy switch
        {
            BudgetRolloverPolicy.Reset => 0m,
            BudgetRolloverPolicy.CarryPositive => signedRemaining > 0m ? signedRemaining : 0m,
            BudgetRolloverPolicy.CarryNegative => signedRemaining < 0m ? signedRemaining : 0m,
            BudgetRolloverPolicy.CarryBoth => signedRemaining,
            _ => throw new ArgumentOutOfRangeException(nameof(policy)),
        };
}