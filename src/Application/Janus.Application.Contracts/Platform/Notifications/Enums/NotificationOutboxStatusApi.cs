namespace Janus.Application.Contracts.Platform.Notifications.Enums;

/// <summary>API-facing notification outbox status.</summary>
public enum NotificationOutboxStatusApi : byte
{
    Pending = 0,
    Processing = 1,
    Sent = 2,
    Failed = 3,
    DeadLetter = 4,
}