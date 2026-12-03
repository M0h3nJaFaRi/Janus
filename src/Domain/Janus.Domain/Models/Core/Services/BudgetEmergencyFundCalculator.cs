namespace Janus.Domain.Models.Core.Services;

/// <summary>
/// Emergency fund target derivation (BUD-05).
/// </summary>
public static class BudgetEmergencyFundCalculator
{
    /// <summary>
    /// Target balance = monthly baseline × months of expenses.
    /// </summary>
    public static decimal ComputeTargetAmount(decimal monthlyBaseline, int targetMonths)
    {
        if (monthlyBaseline < 0m)
            throw new ArgumentOutOfRangeException(nameof(monthlyBaseline));

        if (targetMonths <= 0)
            throw new ArgumentOutOfRangeException(nameof(targetMonths));

        return monthlyBaseline * targetMonths;
    }
}