namespace Janus.Domain.Models.Core.Services;

/// <summary>
/// Weighted-average due date (رأس‌گیری): sum(amount × days) / sum(amount) relative to a reference date (OBL-12).
/// </summary>
public static class RasGiriCalculator
{
    /// <summary>One payable or receivable line with civil due date and face amount.</summary>
    public readonly record struct RasGiriItem(Guid ItemId, DateOnly DueOn, decimal Amount);

    /// <summary>Computed weighted-average offset and implied due date.</summary>
    public readonly record struct RasGiriResult(
        decimal TotalAmount,
        decimal WeightedDayOffset,
        DateOnly WeightedAverageDueOn);

    /// <summary>
    /// Computes the weighted-average day offset and corresponding civil due date.
    /// </summary>
    /// <param name="items">Non-empty collection; every amount must be positive.</param>
    /// <param name="referenceDate">Civil date used as day zero (typically today).</param>
    public static RasGiriResult Compute(IReadOnlyList<RasGiriItem> items, DateOnly referenceDate)
    {
        ArgumentNullException.ThrowIfNull(items);
        if (items.Count == 0)
            throw new ArgumentException("At least one item is required.", nameof(items));

        decimal weightedSum = 0m;
        decimal totalAmount = 0m;

        foreach (var item in items)
        {
            if (item.Amount <= 0m)
                throw new ArgumentOutOfRangeException(nameof(items), "Every amount must be positive.");

            var days = item.DueOn.DayNumber - referenceDate.DayNumber;
            weightedSum += item.Amount * days;
            totalAmount += item.Amount;
        }

        var offset = weightedSum / totalAmount;
        var roundedOffset = (int)Math.Round(offset, MidpointRounding.AwayFromZero);
        var averageDueOn = referenceDate.AddDays(roundedOffset);

        return new RasGiriResult(totalAmount, offset, averageDueOn);
    }
}