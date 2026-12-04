using System.ComponentModel;

namespace Janus.Domain.Models.Core.Aggregate.PlatformNotifications.Enums;

/// <summary>Lifecycle of a persisted notification outbox row.</summary>
public enum NotificationOutboxStatus : byte
{
    /// <summary>Waiting to be dispatched.</summary>
    [Description("در صف")]
    Pending = 0,

    /// <summary>Currently being sent to a provider.</summary>
    [Description("در حال ارسال")]
    Processing = 1,

    /// <summary>Successfully delivered to the provider.</summary>
    [Description("ارسال شد")]
    Sent = 2,

    /// <summary>Failed but eligible for retry.</summary>
    [Description("ناموفق")]
    Failed = 3,

    /// <summary>Exceeded retry budget.</summary>
    [Description("متوقف")]
    DeadLetter = 4,
}