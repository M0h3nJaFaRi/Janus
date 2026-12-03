namespace Janus.Domain.Models.Core.Services;

/// <summary>
/// Suggested monthly contribution for a sinking fund (BUD-08).
/// </summary>
public static class SinkingFundContributionCalculator
{
    /// <summary>
    /// Computes a monthly contribution to reach <paramref name="targetAmount"/> by <paramref name="targetDate"/>.
    /// Uses ceiling division; returns 0 when already funded or no months remain.
    /// </summary>
    public static decimal SuggestMonthlyContribution(
        decimal targetAmount,
        decimal savedAmount,
        DateOnly today,
        DateOnly targetDate)
    {
        if (targetAmount < 0m || savedAmount < 0m)
            throw new ArgumentOutOfRangeException(nameof(targetAmount));

        var remaining = targetAmount - savedAmount;
        if (remaining <= 0m)
            return 0m;

        var months = CountInclusiveMonths(today, targetDate);
        if (months <= 0)
            return remaining;

        return Math.Ceiling(remaining / months);
    }

    internal static int CountInclusiveMonths(DateOnly from, DateOnly to)
    {
        if (to < from)
            return 0;

        return (to.Year - from.Year) * 12 + (to.Month - from.Month) + 1;
    }
}