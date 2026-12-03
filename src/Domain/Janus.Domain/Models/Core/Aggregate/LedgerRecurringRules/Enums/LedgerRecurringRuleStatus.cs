using System.ComponentModel;

namespace Janus.Domain.Models.Core.Aggregate.LedgerRecurringRules.Enums;

/// <summary>Lifecycle status of a recurring rule.</summary>
public enum LedgerRecurringRuleStatus : byte
{
    /// <summary>Scheduler may materialize occurrences.</summary>
    [Description("فعال")]
    Active = 0,

    /// <summary>Paused by the user; no new postings.</summary>
    [Description("متوقف")]
    Paused = 1,

    /// <summary>Ended; schedule will not advance.</summary>
    [Description("پایان‌یافته")]
    Ended = 2,
}