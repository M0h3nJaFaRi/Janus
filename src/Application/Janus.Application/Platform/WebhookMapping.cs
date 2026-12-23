using Janus.Application.Contracts.Platform.Webhooks;
using Janus.Application.Contracts.Platform.Webhooks.Enums;
using Janus.Domain.Models.Core.Aggregate.PlatformWebhooks;
using Janus.Domain.Models.Core.Aggregate.PlatformWebhooks.Entities;
using Janus.Domain.Models.Core.Aggregate.PlatformWebhooks.Enums;

namespace Janus.Application.Platform;

internal static class WebhookMapping
{
    public static WebhookSubscriptionDto ToDto(this WebhookSubscription subscription) =>
        new(subscription.Id, subscription.LedgerId, subscription.Name, subscription.TargetUrl, subscription.IsEnabled, subscription.EventFilter);

    public static WebhookOutboxMessageDto ToDto(this WebhookOutboxMessage message) =>
        new(
            message.Id,
            message.LedgerId,
            message.WebhookSubscriptionId,
            message.DeliveryId,
            message.EventType,
            (WebhookOutboxStatusApi)message.Status,
            message.AttemptCount,
            message.NextAttemptAtUtc,
            message.LastError,
            message.CreatedAt);

    public static WebhookDeliveryLogEntryDto ToDto(this WebhookDeliveryLogEntry entry) =>
        new(entry.Id, entry.DeliveryId, entry.AttemptNumber, entry.Succeeded, entry.HttpStatusCode, entry.ErrorMessage, entry.CreatedAt);
}