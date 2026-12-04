using Janus.Domain.Models.Core.Aggregate.PlatformNotifications.Enums;

namespace Janus.Domain.Models.Core.Services;

/// <summary>
/// Computes UTC fire instants for obligation reminders using Asia/Tehran local civil dates (OBL-10).
/// </summary>
public static class ReminderFireTimeCalculator
{
    /// <summary>Default IANA time zone for user-facing reminder schedules.</summary>
    public const string TehranTimeZoneId = "Asia/Tehran";

    /// <summary>Default local time of day when reminders fire.</summary>
    public static readonly TimeOnly DefaultLocalFireTime = new(9, 0);

    /// <summary>
    /// Resolves the UTC instant when a reminder should fire for a due civil date and offset.
    /// </summary>
    /// <param name="dueOn">Civil due date in Tehran calendar context.</param>
    /// <param name="daysBeforeDue">Non-negative offset before <paramref name="dueOn"/>.</param>
    /// <param name="localFireTime">Local time on the reminder day.</param>
    public static DateTimeOffset ComputeFireAtUtc(DateOnly dueOn, int daysBeforeDue, TimeOnly localFireTime)
    {
        if (daysBeforeDue < 0)
            throw new ArgumentOutOfRangeException(nameof(daysBeforeDue));

        var reminderDate = dueOn.AddDays(-daysBeforeDue);
        var tz = ResolveTehranTimeZone();
        var unspecified = new DateTime(reminderDate.Year, reminderDate.Month, reminderDate.Day, localFireTime.Hour, localFireTime.Minute, localFireTime.Second, DateTimeKind.Unspecified);
        return new DateTimeOffset(unspecified, tz.GetUtcOffset(unspecified));
    }

    /// <summary>Builds a stable deduplication token for one reminder firing.</summary>
    public static string BuildDedupKey(Guid obligationId, Guid dueAnchorId, int daysBeforeDue, DateOnly dueOn, NotificationChannel channel)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(daysBeforeDue);
        return $"{obligationId:N}:{dueAnchorId:N}:{daysBeforeDue}:{dueOn:yyyy-MM-dd}:{(byte)channel}";
    }

    private static TimeZoneInfo ResolveTehranTimeZone()
    {
        try
        {
            return TimeZoneInfo.FindSystemTimeZoneById(TehranTimeZoneId);
        }
        catch (TimeZoneNotFoundException)
        {
            return TimeZoneInfo.FindSystemTimeZoneById("Iran Standard Time");
        }
    }
}