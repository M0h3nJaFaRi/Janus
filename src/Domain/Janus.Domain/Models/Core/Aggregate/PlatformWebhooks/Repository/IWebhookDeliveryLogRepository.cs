using Janus.Domain.Models.Core.Aggregate.PlatformWebhooks.Entities;

namespace Janus.Domain.Models.Core.Aggregate.PlatformWebhooks.Repository;

public interface IWebhookDeliveryLogRepository
{
    Task AddAsync(WebhookDeliveryLogEntry entry, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<WebhookDeliveryLogEntry>> ListForMessageAsync(
        Guid ledgerId,
        Guid webhookOutboxMessageId,
        CancellationToken cancellationToken = default);
}