namespace Janus.Domain.Models.Core.Aggregate.PlatformWebhooks.Enums;

public enum WebhookOutboxStatus : byte
{
    Pending = 0,
    Processing = 1,
    Sent = 2,
    Failed = 3,
    DeadLetter = 4,
}