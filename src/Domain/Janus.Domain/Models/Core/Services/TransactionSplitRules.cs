namespace Janus.Domain.Models.Core.Services;

/// <summary>
/// LED-06 split invariants.
/// </summary>
public static class TransactionSplitRules
{
    /// <summary>
    /// Ensures split lines are non-empty and sum exactly to the transaction total.
    /// </summary>
    public static void EnsureSplitsSumToTotal(decimal transactionAmount, IReadOnlyList<decimal> splitAmounts)
    {
        if (splitAmounts.Count == 0)
            throw new ArgumentException("At least one category split is required.", nameof(splitAmounts));

        if (splitAmounts.Any(a => a <= 0m))
            throw new ArgumentOutOfRangeException(nameof(splitAmounts), "Each split amount must be positive.");

        var sum = splitAmounts.Sum();
        if (sum != transactionAmount)
            throw new ArgumentException($"Split amounts must sum to {transactionAmount}; got {sum}.", nameof(splitAmounts));
    }
}