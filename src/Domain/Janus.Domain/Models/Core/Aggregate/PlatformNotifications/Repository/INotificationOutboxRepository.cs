using Janus.Domain.Models.Core.Aggregate.PlatformNotifications;

namespace Janus.Domain.Models.Core.Aggregate.PlatformNotifications.Repository;

/// <summary>Persistence port for the notification outbox.</summary>
public interface INotificationOutboxRepository
{
    Task<NotificationOutboxMessage?> GetByDeliveryIdAsync(Guid deliveryId, CancellationToken cancellationToken = default);

    Task<NotificationOutboxMessage?> GetByIdForUpdateAsync(Guid ledgerId, Guid messageId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<NotificationOutboxMessage>> ListDueForDispatchAsync(DateTimeOffset asOfUtc, int take, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<NotificationOutboxMessage>> ListForLedgerAsync(Guid ledgerId, int take, CancellationToken cancellationToken = default);

    Task AddAsync(NotificationOutboxMessage message, CancellationToken cancellationToken = default);
}