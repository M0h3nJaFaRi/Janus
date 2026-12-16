using Common.Domain.Events;

namespace Janus.Domain.Models.Core.Aggregate.PlatformWebhooks.Events;

public sealed record WebhookOutboxMessageCreatedEvent(
    Guid LedgerId,
    Guid MessageId,
    Guid DeliveryId,
    Guid SubscriptionId,
    DateTimeOffset OccurredAtUtc) : DomainEvent(OccurredAtUtc);