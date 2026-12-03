using Janus.Domain.Models.Core.Aggregate.LedgerRecurringRules.Enums;

namespace Janus.Domain.Models.Core.Services;

/// <summary>Expands RRULE-like schedules into civil occurrence dates (LED-10).</summary>
public static class RecurringScheduleEnumerator
{
    /// <summary>
    /// Yields scheduled dates from <paramref name="inclusiveFrom"/> through <paramref name="inclusiveThrough"/>.
    /// </summary>
    public static IEnumerable<DateOnly> Enumerate(
        LedgerRecurringFrequency frequency,
        ushort interval,
        DateOnly scheduleStartOn,
        DateOnly? scheduleEndOn,
        DayOfWeek? dayOfWeek,
        byte? dayOfMonth,
        byte? monthOfYear,
        DateOnly inclusiveFrom,
        DateOnly inclusiveThrough)
    {
        if (interval < 1)
            throw new ArgumentOutOfRangeException(nameof(interval));

        if (inclusiveThrough < inclusiveFrom)
            yield break;

        var end = scheduleEndOn is { } e && e < inclusiveThrough ? e : inclusiveThrough;

        switch (frequency)
        {
            case LedgerRecurringFrequency.Daily:
                foreach (var day in EnumerateDaily(interval, scheduleStartOn, end, inclusiveFrom))
                    yield return day;
                break;
            case LedgerRecurringFrequency.Weekly:
                if (dayOfWeek is null)
                    throw new ArgumentException("Weekly recurrence requires dayOfWeek.", nameof(dayOfWeek));

                foreach (var day in EnumerateWeekly(interval, scheduleStartOn, end, inclusiveFrom, dayOfWeek.Value))
                    yield return day;
                break;
            case LedgerRecurringFrequency.Monthly:
                if (dayOfMonth is null || dayOfMonth is < 1 or > 31)
                    throw new ArgumentException("Monthly recurrence requires dayOfMonth between 1 and 31.", nameof(dayOfMonth));

                foreach (var day in EnumerateMonthly(interval, scheduleStartOn, end, inclusiveFrom, dayOfMonth.Value))
                    yield return day;
                break;
            case LedgerRecurringFrequency.Yearly:
                if (dayOfMonth is null || monthOfYear is null)
                    throw new ArgumentException("Yearly recurrence requires monthOfYear and dayOfMonth.", nameof(monthOfYear));

                foreach (var day in EnumerateYearly(interval, scheduleStartOn, end, inclusiveFrom, monthOfYear.Value, dayOfMonth.Value))
                    yield return day;
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(frequency));
        }
    }

    private static IEnumerable<DateOnly> EnumerateDaily(ushort interval, DateOnly start, DateOnly end, DateOnly from)
    {
        var cursor = start;
        if (cursor < from)
        {
            var daysBetween = from.DayNumber - start.DayNumber;
            var steps = (daysBetween + interval - 1) / interval;
            cursor = start.AddDays(steps * interval);
        }

        while (cursor <= end)
        {
            if (cursor >= from)
                yield return cursor;

            cursor = cursor.AddDays(interval);
        }
    }

    private static IEnumerable<DateOnly> EnumerateWeekly(ushort interval, DateOnly start, DateOnly end, DateOnly from, DayOfWeek targetDay)
    {
        var cursor = start;
        while (cursor.DayOfWeek != targetDay && cursor <= end)
            cursor = cursor.AddDays(1);

        if (cursor > end)
            yield break;

        if (cursor < from)
        {
            var daysBetween = from.DayNumber - cursor.DayNumber;
            var periodDays = interval * 7;
            var periods = daysBetween / periodDays;
            cursor = cursor.AddDays(periods * periodDays);
            if (cursor < from)
                cursor = cursor.AddDays(periodDays);
        }

        var stride = interval * 7;
        while (cursor <= end)
        {
            if (cursor >= start && cursor >= from)
                yield return cursor;

            cursor = cursor.AddDays(stride);
        }
    }

    private static IEnumerable<DateOnly> EnumerateMonthly(ushort interval, DateOnly start, DateOnly end, DateOnly from, int dayOfMonth)
    {
        var cursor = new DateOnly(start.Year, start.Month, 1);
        while (cursor <= end)
        {
            var candidate = ClampDay(cursor.Year, cursor.Month, dayOfMonth);
            if (candidate >= start && candidate <= end && candidate >= from)
                yield return candidate;

            cursor = cursor.AddMonths(interval);
        }
    }

    private static IEnumerable<DateOnly> EnumerateYearly(ushort interval, DateOnly start, DateOnly end, DateOnly from, int month, int dayOfMonth)
    {
        var year = start.Year;
        while (true)
        {
            var candidate = ClampDay(year, month, dayOfMonth);
            if (candidate > end)
                yield break;

            if (candidate >= start && candidate >= from)
                yield return candidate;

            year += interval;
        }
    }

    private static DateOnly ClampDay(int year, int month, int dayOfMonth)
    {
        var daysInMonth = DateTime.DaysInMonth(year, month);
        var day = Math.Min(dayOfMonth, daysInMonth);
        return new DateOnly(year, month, day);
    }
}