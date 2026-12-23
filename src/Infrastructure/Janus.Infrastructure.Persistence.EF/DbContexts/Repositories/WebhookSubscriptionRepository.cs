using Janus.Domain.Models.Core.Aggregate.PlatformWebhooks;
using Janus.Domain.Models.Core.Aggregate.PlatformWebhooks.Repository;
using Microsoft.EntityFrameworkCore;

namespace Janus.Infrastructure.Persistence.EF.DbContexts.Repositories;

internal sealed class WebhookSubscriptionRepository(JanusDbContext dbContext) : IWebhookSubscriptionRepository
{
    public async Task AddAsync(WebhookSubscription subscription, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(subscription);
        await dbContext.WebhookSubscriptions.AddAsync(subscription, cancellationToken);
    }

    public Task<WebhookSubscription?> GetByIdAsync(Guid ledgerId, Guid subscriptionId, CancellationToken cancellationToken = default) =>
        dbContext.WebhookSubscriptions.AsNoTracking()
            .FirstOrDefaultAsync(s => s.LedgerId == ledgerId && s.Id == subscriptionId, cancellationToken);

    public Task<WebhookSubscription?> GetByIdForUpdateAsync(Guid ledgerId, Guid subscriptionId, CancellationToken cancellationToken = default) =>
        dbContext.WebhookSubscriptions
            .FirstOrDefaultAsync(s => s.LedgerId == ledgerId && s.Id == subscriptionId, cancellationToken);

    public async Task<IReadOnlyList<WebhookSubscription>> ListAsync(Guid ledgerId, CancellationToken cancellationToken = default) =>
        await dbContext.WebhookSubscriptions.AsNoTracking()
            .Where(s => s.LedgerId == ledgerId)
            .OrderBy(s => s.Name)
            .ThenBy(s => s.Id)
            .ToListAsync(cancellationToken);
}