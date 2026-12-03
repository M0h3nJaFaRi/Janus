using System.ComponentModel;

namespace Janus.Domain.Models.Core.Aggregate.LedgerRecurringRules.Enums;

/// <summary>Recurrence cadence for a ledger recurring rule (LED-10).</summary>
public enum LedgerRecurringFrequency : byte
{
    /// <summary>Every N calendar days.</summary>
    [Description("روزانه")]
    Daily = 0,

    /// <summary>Every N weeks on a weekday.</summary>
    [Description("هفتگی")]
    Weekly = 1,

    /// <summary>Every N months on a day-of-month.</summary>
    [Description("ماهانه")]
    Monthly = 2,

    /// <summary>Every N years on a month and day.</summary>
    [Description("سالانه")]
    Yearly = 3,
}