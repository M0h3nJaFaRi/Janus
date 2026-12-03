namespace Janus.Domain.Models.Core.Services;

/// <summary>
/// Pure budget progress math for category caps and envelope assignment (BUD-01, BUD-03).
/// </summary>
public static class BudgetCategoryProgressCalculator
{
    /// <summary>
    /// Default progress percentages at which the client may show cap warnings (BUD-03).
    /// </summary>
    public static readonly decimal[] DefaultCapWarningThresholdPercents = [80m, 90m, 100m];

    /// <summary>
    /// Computes category budget progress for one allocation row.
    /// </summary>
    public static CategoryBudgetProgress ComputeCategoryProgress(
        decimal plannedAmount,
        decimal rolloverCarryIn,
        decimal activityAmount)
    {
        var effectiveCeiling = plannedAmount + rolloverCarryIn;
        var remaining = effectiveCeiling - activityAmount;
        var progressPercent = ComputeProgressPercent(effectiveCeiling, activityAmount);
        var isOverCap = activityAmount > effectiveCeiling;

        return new CategoryBudgetProgress(
            effectiveCeiling,
            activityAmount,
            remaining,
            progressPercent,
            isOverCap);
    }

    /// <summary>
    /// Computes envelope assignment progress when activity is tied to a linked category.
    /// </summary>
    public static EnvelopeBudgetProgress ComputeEnvelopeProgress(decimal assignedAmount, decimal activityAmount)
    {
        var available = assignedAmount - activityAmount;
        var progressPercent = ComputeProgressPercent(assignedAmount, activityAmount);
        var isOverAssigned = activityAmount > assignedAmount;

        return new EnvelopeBudgetProgress(
            assignedAmount,
            activityAmount,
            available,
            progressPercent,
            isOverAssigned);
    }

    /// <summary>
    /// Progress percent in 0–100+ range; null when ceiling is zero and activity is positive.
    /// </summary>
    public static decimal? ComputeProgressPercent(decimal ceiling, decimal activity)
    {
        if (ceiling <= 0m)
            return activity > 0m ? null : 0m;

        return Math.Round(activity / ceiling * 100m, 4, MidpointRounding.ToEven);
    }

    /// <summary>
    /// Category cap progress snapshot.
    /// </summary>
    public sealed record CategoryBudgetProgress(
        decimal EffectiveCeiling,
        decimal ActivityAmount,
        decimal Remaining,
        decimal? ProgressPercent,
        bool IsOverCap);

    /// <summary>
    /// Envelope assignment progress snapshot.
    /// </summary>
    public sealed record EnvelopeBudgetProgress(
        decimal AssignedAmount,
        decimal ActivityAmount,
        decimal Available,
        decimal? ProgressPercent,
        bool IsOverAssigned);
}