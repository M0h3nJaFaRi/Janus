using Common.Domain.Events;

namespace Janus.Domain.Models.Core.Aggregate.PlatformNotifications.Events;

/// <summary>Raised when a notification outbox row is soft-deleted.</summary>
public sealed record NotificationOutboxMessageDeletedEvent(
    Guid LedgerId,
    Guid MessageId,
    DateTimeOffset OccurredAtUtc) : DomainEvent(OccurredAtUtc);