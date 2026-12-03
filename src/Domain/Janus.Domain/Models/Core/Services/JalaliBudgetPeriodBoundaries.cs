using System.Globalization;
using Janus.Domain.Models.Core.Aggregate.BudgetPeriods.Enums;

namespace Janus.Domain.Models.Core.Services;

/// <summary>
/// Resolves inclusive Gregorian bounds for Jalali budget months (M2 B1).
/// </summary>
public static class JalaliBudgetPeriodBoundaries
{
    private static readonly PersianCalendar Calendar = new();

    /// <summary>
    /// Inclusive civil start and end dates for a budget window.
    /// </summary>
    public readonly record struct PeriodBounds(DateOnly StartInclusive, DateOnly EndInclusive);

    /// <summary>
    /// Number of days in a Jalali month for the given year.
    /// </summary>
    public static int DaysInJalaliMonth(int jalaliYear, int jalaliMonth)
    {
        if (jalaliMonth is < 1 or > 12)
            throw new ArgumentOutOfRangeException(nameof(jalaliMonth), "Jalali month must be between 1 and 12.");

        return Calendar.GetDaysInMonth(jalaliYear, jalaliMonth);
    }

    /// <summary>
    /// Returns inclusive Gregorian bounds for a Jalali year/month.
    /// </summary>
    public static PeriodBounds ForJalaliMonth(int jalaliYear, int jalaliMonth)
    {
        if (jalaliYear < 1)
            throw new ArgumentOutOfRangeException(nameof(jalaliYear));

        var lastDay = DaysInJalaliMonth(jalaliYear, jalaliMonth);
        var start = JalaliCalendarConversion.ToGregorian(jalaliYear, jalaliMonth, 1);
        var end = JalaliCalendarConversion.ToGregorian(jalaliYear, jalaliMonth, lastDay);
        return new PeriodBounds(start, end);
    }

    /// <summary>
    /// Jalali year/month that contains the given Gregorian civil date (Jalali calendar only).
    /// </summary>
    public static (int Year, int Month) ResolveJalaliMonth(DateOnly gregorian)
    {
        var jalali = JalaliCalendarConversion.ToJalali(gregorian);
        return (jalali.Year, jalali.Month);
    }

    /// <summary>
    /// Returns bounds for a period of the given calendar kind (only Jalali implemented in B1).
    /// </summary>
    public static PeriodBounds ResolveBounds(BudgetPeriodCalendarKind kind, int jalaliYear, int jalaliMonth)
    {
        return kind switch
        {
            BudgetPeriodCalendarKind.Jalali => ForJalaliMonth(jalaliYear, jalaliMonth),
            _ => throw new ArgumentOutOfRangeException(nameof(kind)),
        };
    }

    /// <summary>
    /// True when <paramref name="date"/> falls within inclusive bounds.
    /// </summary>
    public static bool Contains(DateOnly date, PeriodBounds bounds) =>
        date >= bounds.StartInclusive && date <= bounds.EndInclusive;
}