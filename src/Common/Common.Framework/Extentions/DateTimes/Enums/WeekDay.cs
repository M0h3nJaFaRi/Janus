using System.ComponentModel;

namespace Common.Framework.Extentions.DateTimes.Enums;

/// <summary>
/// Day of week in the Iranian civil calendar (week starts on Saturday).
/// </summary>
public enum WeekDay : byte
{
    /// <summary>
    /// Saturday.
    /// </summary>
    [Description("شنبه")]
    Saturday = 0,

    /// <summary>
    /// Sunday.
    /// </summary>
    [Description("یکشنبه")]
    Sunday = 1,

    /// <summary>
    /// Monday.
    /// </summary>
    [Description("دوشنبه")]
    Monday = 2,

    /// <summary>
    /// Tuesday.
    /// </summary>
    [Description("سه‌شنبه")]
    Tuesday = 3,

    /// <summary>
    /// Wednesday.
    /// </summary>
    [Description("چهارشنبه")]
    Wednesday = 4,

    /// <summary>
    /// Thursday.
    /// </summary>
    [Description("پنجشنبه")]
    Thursday = 5,

    /// <summary>
    /// Friday.
    /// </summary>
    [Description("جمعه")]
    Friday = 6,
}