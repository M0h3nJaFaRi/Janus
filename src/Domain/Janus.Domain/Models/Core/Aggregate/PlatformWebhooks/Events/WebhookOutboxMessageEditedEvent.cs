using Common.Domain.Events;

namespace Janus.Domain.Models.Core.Aggregate.PlatformWebhooks.Events;

public sealed record WebhookOutboxMessageEditedEvent(Guid LedgerId, Guid MessageId, DateTimeOffset OccurredAtUtc)
    : DomainEvent(OccurredAtUtc);