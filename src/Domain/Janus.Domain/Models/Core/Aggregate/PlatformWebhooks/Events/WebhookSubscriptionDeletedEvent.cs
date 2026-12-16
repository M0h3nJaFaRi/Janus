using Common.Domain.Events;

namespace Janus.Domain.Models.Core.Aggregate.PlatformWebhooks.Events;

public sealed record WebhookSubscriptionDeletedEvent(Guid LedgerId, Guid SubscriptionId, DateTimeOffset OccurredAtUtc)
    : DomainEvent(OccurredAtUtc);