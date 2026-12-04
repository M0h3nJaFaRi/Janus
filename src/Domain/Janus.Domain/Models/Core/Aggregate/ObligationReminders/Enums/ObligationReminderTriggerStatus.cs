using System.ComponentModel;

namespace Janus.Domain.Models.Core.Aggregate.ObligationReminders.Enums;

/// <summary>Server-side reminder trigger dispatch status (OBL-10).</summary>
public enum ObligationReminderTriggerStatus : byte
{
    /// <summary>Scheduled and not yet enqueued to the notification outbox.</summary>
    [Description("در انتظار")]
    Pending = 0,

    /// <summary>Outbox row created for this trigger.</summary>
    [Description("صف اعلان")]
    Enqueued = 1,

    /// <summary>Cancelled because the obligation anchor is no longer active.</summary>
    [Description("لغو شده")]
    Cancelled = 2,

    /// <summary>Skipped because the due anchor changed or schedule was disabled.</summary>
    [Description("رد شده")]
    Superseded = 3,
}