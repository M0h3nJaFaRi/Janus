using Common.Domain.Core;
using Janus.Infrastructure.Persistence.EF.DbContexts;
using Janus.Domain.Models.Core.Abstractions;
using Janus.Domain.Models.Core.Aggregate.PlatformLogging.Entities;
using Janus.Domain.Models.Core.Aggregate.PlatformSync;
using Janus.Domain.Models.Core.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace Janus.Infrastructure.Persistence.EF.Sync;

internal static class ChangeLogAppender
{
    public static async Task AppendAsync(JanusDbContext db, CancellationToken cancellationToken)
    {
        var entries = db.ChangeTracker.Entries()
            .Where(e => e.State is EntityState.Added or EntityState.Modified)
            .Where(IsSyncTrackedChange)
            .ToList();

        if (entries.Count == 0)
            return;

        var occurredAt = DateTimeOffset.UtcNow;
        foreach (var group in entries.GroupBy(e => ((ILedgerScoped)e.Entity).LedgerId))
        {
            var ledgerId = group.Key;
            var cursor = await db.LedgerSyncCursors
                .FirstOrDefaultAsync(c => c.LedgerId == ledgerId, cancellationToken)
                .ConfigureAwait(false);

            if (cursor is null)
            {
                cursor = LedgerSyncCursor.Create(ledgerId);
                await db.LedgerSyncCursors.AddAsync(cursor, cancellationToken).ConfigureAwait(false);
            }

            foreach (var entry in group)
            {
                var entity = (Entity<Guid>)entry.Entity;
                var operation = ResolveOperation(entry, entity);
                var seq = cursor.TakeNext();
                var change = ChangeLog.Create(
                    ledgerId,
                    seq,
                    Guid.CreateVersion7(),
                    SyncEntityTypes.For(entity.GetType()),
                    entity.Id,
                    operation,
                    occurredAt);

                await db.ChangeLogs.AddAsync(change, cancellationToken).ConfigureAwait(false);
            }
        }
    }

    private static bool IsSyncTrackedChange(EntityEntry entry)
    {
        var type = entry.Entity.GetType();
        if (!SyncEntityTypes.IsTracked(type))
            return false;

        return entry.Entity is ILedgerScoped and Entity<Guid>;
    }

    private static string ResolveOperation(EntityEntry entry, Entity<Guid> entity) =>
        entity.IsDeleted ? "delete" : "upsert";
}