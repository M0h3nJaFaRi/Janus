using Common.Domain.Events;

namespace Janus.Domain.Models.Core.Aggregate.PlatformNotifications.Events;

/// <summary>Raised when a notification outbox row changes.</summary>
public sealed record NotificationOutboxMessageEditedEvent(
    Guid LedgerId,
    Guid MessageId,
    DateTimeOffset OccurredAtUtc) : DomainEvent(OccurredAtUtc);