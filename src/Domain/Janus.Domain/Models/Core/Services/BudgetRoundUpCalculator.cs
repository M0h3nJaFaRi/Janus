namespace Janus.Domain.Models.Core.Services;

/// <summary>
/// Round-up spare change math (BUD-06).
/// </summary>
public static class BudgetRoundUpCalculator
{
    /// <summary>
    /// Spare amount rounded up to the next multiple of <paramref name="increment"/> (strictly positive).
    /// </summary>
    public static decimal ComputeRoundUpSpare(decimal transactionAmount, decimal increment)
    {
        if (increment <= 0m)
            throw new ArgumentOutOfRangeException(nameof(increment));

        if (transactionAmount < 0m)
            throw new ArgumentOutOfRangeException(nameof(transactionAmount));

        var rounded = Math.Ceiling(transactionAmount / increment) * increment;
        return rounded - transactionAmount;
    }
}