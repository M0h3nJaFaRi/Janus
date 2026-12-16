using Common.Domain.Events;

namespace Janus.Domain.Models.Core.Aggregate.PlatformWebhooks.Events;

public sealed record WebhookSubscriptionEditedEvent(Guid LedgerId, Guid SubscriptionId, DateTimeOffset OccurredAtUtc)
    : DomainEvent(OccurredAtUtc);