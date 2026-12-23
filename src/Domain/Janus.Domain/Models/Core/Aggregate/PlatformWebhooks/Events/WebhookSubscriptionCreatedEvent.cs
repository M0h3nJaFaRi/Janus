using Common.Domain.Events;

namespace Janus.Domain.Models.Core.Aggregate.PlatformWebhooks.Events;

public sealed record WebhookSubscriptionCreatedEvent(Guid LedgerId, Guid SubscriptionId, DateTimeOffset OccurredAtUtc)
    : DomainEvent(OccurredAtUtc);