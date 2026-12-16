using Janus.Domain.Models.Core.Aggregate.PlatformWebhooks.Entities;
using Janus.Domain.Models.Core.Aggregate.PlatformWebhooks.Repository;
using Microsoft.EntityFrameworkCore;

namespace Janus.Infrastructure.Persistence.EF.DbContexts.Repositories;

internal sealed class WebhookDeliveryLogRepository(JanusDbContext dbContext) : IWebhookDeliveryLogRepository
{
    public async Task AddAsync(WebhookDeliveryLogEntry entry, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(entry);
        await dbContext.WebhookDeliveryLogEntries.AddAsync(entry, cancellationToken);
    }

    public async Task<IReadOnlyList<WebhookDeliveryLogEntry>> ListForMessageAsync(
        Guid ledgerId,
        Guid webhookOutboxMessageId,
        CancellationToken cancellationToken = default) =>
        await dbContext.WebhookDeliveryLogEntries.AsNoTracking()
            .Where(e => e.LedgerId == ledgerId && e.WebhookOutboxMessageId == webhookOutboxMessageId)
            .OrderBy(e => e.AttemptNumber)
            .ThenBy(e => e.CreatedAt)
            .ToListAsync(cancellationToken);
}