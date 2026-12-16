namespace Janus.Application.Contracts.Platform.Webhooks.Enums;

public enum WebhookOutboxStatusApi : byte
{
    Pending = 0,
    Processing = 1,
    Sent = 2,
    Failed = 3,
    DeadLetter = 4,
}