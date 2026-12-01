using System.Globalization;

namespace Janus.Domain.Models.Core.Services;

/// <summary>
/// Jalali (Persian) civil date conversion for LED-09 backend utilities. Uses BCL calendar; no wall clock.
/// </summary>
public static class JalaliCalendarConversion
{
    private static readonly PersianCalendar Calendar = new();

    /// <summary>
    /// Jalali calendar components for a Gregorian civil date.
    /// </summary>
    public readonly record struct JalaliDate(int Year, int Month, int Day);

    /// <summary>
    /// Converts a Gregorian <see cref="DateOnly"/> to Jalali components.
    /// </summary>
    public static JalaliDate ToJalali(DateOnly gregorian)
    {
        var dt = gregorian.ToDateTime(TimeOnly.MinValue, DateTimeKind.Unspecified);
        return new JalaliDate(
            Calendar.GetYear(dt),
            Calendar.GetMonth(dt),
            Calendar.GetDayOfMonth(dt));
    }

    /// <summary>
    /// Converts Jalali civil components to Gregorian <see cref="DateOnly"/>.
    /// </summary>
    public static DateOnly ToGregorian(int jalaliYear, int jalaliMonth, int jalaliDay)
    {
        var dt = Calendar.ToDateTime(jalaliYear, jalaliMonth, jalaliDay, 0, 0, 0, 0);
        return DateOnly.FromDateTime(dt);
    }

    /// <summary>
    /// Formats a Jalali date as yyyy/MM/dd for API presentation layers.
    /// </summary>
    public static string FormatJalali(JalaliDate date) =>
        $"{date.Year:0000}/{date.Month:00}/{date.Day:00}";
}