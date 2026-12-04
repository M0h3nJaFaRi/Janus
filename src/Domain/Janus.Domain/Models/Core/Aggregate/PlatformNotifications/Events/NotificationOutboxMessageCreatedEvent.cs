using Common.Domain.Events;
using Janus.Domain.Models.Core.Aggregate.PlatformNotifications.Enums;

namespace Janus.Domain.Models.Core.Aggregate.PlatformNotifications.Events;

/// <summary>Raised when a notification outbox row is inserted.</summary>
public sealed record NotificationOutboxMessageCreatedEvent(
    Guid LedgerId,
    Guid MessageId,
    Guid DeliveryId,
    NotificationChannel Channel,
    DateTimeOffset OccurredAtUtc) : DomainEvent(OccurredAtUtc);