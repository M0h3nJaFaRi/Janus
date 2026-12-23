using Janus.Domain.Models.Core.Aggregate.PlatformWebhooks;
using Janus.Domain.Models.Core.Aggregate.PlatformWebhooks.Enums;
using Janus.Domain.Models.Core.Aggregate.PlatformWebhooks.Repository;
using Microsoft.EntityFrameworkCore;

namespace Janus.Infrastructure.Persistence.EF.DbContexts.Repositories;

internal sealed class WebhookOutboxRepository(JanusDbContext dbContext) : IWebhookOutboxRepository
{
    public Task<WebhookOutboxMessage?> GetByDeliveryIdAsync(Guid deliveryId, CancellationToken cancellationToken = default) =>
        dbContext.WebhookOutboxMessages.AsNoTracking()
            .FirstOrDefaultAsync(m => m.DeliveryId == deliveryId, cancellationToken);

    public Task<WebhookOutboxMessage?> GetByIdForUpdateAsync(Guid ledgerId, Guid messageId, CancellationToken cancellationToken = default) =>
        dbContext.WebhookOutboxMessages
            .FirstOrDefaultAsync(m => m.LedgerId == ledgerId && m.Id == messageId, cancellationToken);

    public async Task<IReadOnlyList<WebhookOutboxMessage>> ListDueForDispatchAsync(
        DateTimeOffset asOfUtc,
        int take,
        CancellationToken cancellationToken = default)
    {
        var size = Math.Clamp(take, 1, 200);
        return await dbContext.WebhookOutboxMessages
            .Where(m => (m.Status == WebhookOutboxStatus.Pending || m.Status == WebhookOutboxStatus.Failed)
                && m.NextAttemptAtUtc != null
                && m.NextAttemptAtUtc <= asOfUtc)
            .OrderBy(m => m.NextAttemptAtUtc)
            .Take(size)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<WebhookOutboxMessage>> ListForLedgerAsync(Guid ledgerId, int take, CancellationToken cancellationToken = default)
    {
        var size = Math.Clamp(take, 1, 200);
        return await dbContext.WebhookOutboxMessages.AsNoTracking()
            .Where(m => m.LedgerId == ledgerId)
            .OrderByDescending(m => m.CreatedAt)
            .Take(size)
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(WebhookOutboxMessage message, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(message);
        await dbContext.WebhookOutboxMessages.AddAsync(message, cancellationToken);
    }
}