namespace Janus.Domain.Models.Core.Services;

/// <summary>Derives accrual period boundaries from plan settings.</summary>
public static class DepositInterestPeriodEnumerator
{
    /// <summary>Returns period end dates due on or before <paramref name="inclusiveThrough"/>.</summary>
    public static IEnumerable<(DateOnly PeriodStartOn, DateOnly PeriodEndOn)> EnumerateDue(
        DateOnly accruesFrom,
        byte accrualDayOfMonth,
        DateOnly inclusiveThrough)
    {
        if (accrualDayOfMonth is < 1 or > 28)
            throw new ArgumentOutOfRangeException(nameof(accrualDayOfMonth));

        if (inclusiveThrough < accruesFrom)
            yield break;

        var periodEnd = FirstPeriodEndOnOrAfter(accruesFrom, accrualDayOfMonth);
        DateOnly? previousEnd = null;

        while (periodEnd <= inclusiveThrough)
        {
            var start = previousEnd?.AddDays(1) ?? accruesFrom;
            if (periodEnd >= accruesFrom)
                yield return (start, periodEnd);

            previousEnd = periodEnd;
            periodEnd = NextPeriodEnd(periodEnd, accrualDayOfMonth);
        }
    }

    private static DateOnly FirstPeriodEndOnOrAfter(DateOnly accruesFrom, byte accrualDay)
    {
        var day = Math.Min(accrualDay, DateTime.DaysInMonth(accruesFrom.Year, accruesFrom.Month));
        var candidate = new DateOnly(accruesFrom.Year, accruesFrom.Month, day);
        if (candidate >= accruesFrom)
            return candidate;

        var nextMonth = accruesFrom.AddMonths(1);
        day = Math.Min(accrualDay, DateTime.DaysInMonth(nextMonth.Year, nextMonth.Month));
        return new DateOnly(nextMonth.Year, nextMonth.Month, day);
    }

    private static DateOnly NextPeriodEnd(DateOnly previousEnd, byte accrualDay)
    {
        var nextMonth = previousEnd.AddMonths(1);
        var day = Math.Min(accrualDay, DateTime.DaysInMonth(nextMonth.Year, nextMonth.Month));
        return new DateOnly(nextMonth.Year, nextMonth.Month, day);
    }
}