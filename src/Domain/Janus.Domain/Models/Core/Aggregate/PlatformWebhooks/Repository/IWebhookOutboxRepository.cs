using Janus.Domain.Models.Core.Aggregate.PlatformWebhooks;

namespace Janus.Domain.Models.Core.Aggregate.PlatformWebhooks.Repository;

public interface IWebhookOutboxRepository
{
    Task<WebhookOutboxMessage?> GetByDeliveryIdAsync(Guid deliveryId, CancellationToken cancellationToken = default);

    Task<WebhookOutboxMessage?> GetByIdForUpdateAsync(Guid ledgerId, Guid messageId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<WebhookOutboxMessage>> ListDueForDispatchAsync(DateTimeOffset asOfUtc, int take, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<WebhookOutboxMessage>> ListForLedgerAsync(Guid ledgerId, int take, CancellationToken cancellationToken = default);

    Task AddAsync(WebhookOutboxMessage message, CancellationToken cancellationToken = default);
}