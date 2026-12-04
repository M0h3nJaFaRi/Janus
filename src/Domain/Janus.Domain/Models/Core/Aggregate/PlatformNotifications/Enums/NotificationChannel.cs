using System.ComponentModel;

namespace Janus.Domain.Models.Core.Aggregate.PlatformNotifications.Enums;

/// <summary>Delivery channel for server-side notifications (PLT-07).</summary>
public enum NotificationChannel : byte
{
    /// <summary>Mobile or web push notification.</summary>
    [Description("پوش")]
    Push = 0,

    /// <summary>SMS text message.</summary>
    [Description("پیامک")]
    Sms = 1,
}