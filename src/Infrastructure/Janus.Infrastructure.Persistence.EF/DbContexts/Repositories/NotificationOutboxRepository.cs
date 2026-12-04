using Janus.Domain.Models.Core.Aggregate.PlatformNotifications;
using Janus.Domain.Models.Core.Aggregate.PlatformNotifications.Enums;
using Janus.Domain.Models.Core.Aggregate.PlatformNotifications.Repository;
using Microsoft.EntityFrameworkCore;

namespace Janus.Infrastructure.Persistence.EF.DbContexts.Repositories;

internal sealed class NotificationOutboxRepository(JanusDbContext dbContext) : INotificationOutboxRepository
{
    public Task<NotificationOutboxMessage?> GetByDeliveryIdAsync(Guid deliveryId, CancellationToken cancellationToken = default) =>
        dbContext.NotificationOutboxMessages.AsNoTracking()
            .FirstOrDefaultAsync(m => m.DeliveryId == deliveryId, cancellationToken);

    public Task<NotificationOutboxMessage?> GetByIdForUpdateAsync(Guid ledgerId, Guid messageId, CancellationToken cancellationToken = default) =>
        dbContext.NotificationOutboxMessages
            .FirstOrDefaultAsync(m => m.LedgerId == ledgerId && m.Id == messageId, cancellationToken);

    public async Task<IReadOnlyList<NotificationOutboxMessage>> ListDueForDispatchAsync(
        DateTimeOffset asOfUtc,
        int take,
        CancellationToken cancellationToken = default)
    {
        var size = Math.Clamp(take, 1, 200);
        return await dbContext.NotificationOutboxMessages
            .Where(m => (m.Status == NotificationOutboxStatus.Pending || m.Status == NotificationOutboxStatus.Failed)
                && m.NextAttemptAtUtc != null
                && m.NextAttemptAtUtc <= asOfUtc)
            .OrderBy(m => m.NextAttemptAtUtc)
            .Take(size)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<NotificationOutboxMessage>> ListForLedgerAsync(Guid ledgerId, int take, CancellationToken cancellationToken = default)
    {
        var size = Math.Clamp(take, 1, 200);
        return await dbContext.NotificationOutboxMessages.AsNoTracking()
            .Where(m => m.LedgerId == ledgerId)
            .OrderByDescending(m => m.CreatedAt)
            .Take(size)
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(NotificationOutboxMessage message, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(message);
        await dbContext.NotificationOutboxMessages.AddAsync(message, cancellationToken);
    }
}