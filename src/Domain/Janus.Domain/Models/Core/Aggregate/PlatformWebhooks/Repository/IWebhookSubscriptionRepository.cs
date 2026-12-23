using Janus.Domain.Models.Core.Aggregate.PlatformWebhooks;

namespace Janus.Domain.Models.Core.Aggregate.PlatformWebhooks.Repository;

public interface IWebhookSubscriptionRepository
{
    Task AddAsync(WebhookSubscription subscription, CancellationToken cancellationToken = default);

    Task<WebhookSubscription?> GetByIdAsync(Guid ledgerId, Guid subscriptionId, CancellationToken cancellationToken = default);

    Task<WebhookSubscription?> GetByIdForUpdateAsync(Guid ledgerId, Guid subscriptionId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<WebhookSubscription>> ListAsync(Guid ledgerId, CancellationToken cancellationToken = default);
}