using Janus.Domain.Models.Core.Aggregate.PlatformLogging.Entities;
using Janus.Domain.Models.Core.Aggregate.PlatformLogging.Repository;
using Janus.Domain.Models.Core.Aggregate.PlatformSync;
using Microsoft.EntityFrameworkCore;

namespace Janus.Infrastructure.Persistence.EF.DbContexts.Repositories;

internal sealed class ChangeLogRepository(JanusDbContext dbContext) : IChangeLogRepository
{
    public async Task<ulong> GetLatestSeqAsync(Guid ledgerId, CancellationToken cancellationToken = default)
    {
        var fromCursor = await dbContext.LedgerSyncCursors.AsNoTracking()
            .Where(c => c.LedgerId == ledgerId)
            .Select(c => c.NextSeq)
            .FirstOrDefaultAsync(cancellationToken)
            .ConfigureAwait(false);

        if (fromCursor > 0)
            return fromCursor - 1;

        return await dbContext.ChangeLogs.AsNoTracking()
            .Where(c => c.LedgerId == ledgerId)
            .MaxAsync(c => (ulong?)c.Seq, cancellationToken)
            .ConfigureAwait(false) ?? 0;
    }

    public async Task<IReadOnlyList<ChangeLog>> ListAfterSeqAsync(
        Guid ledgerId,
        ulong afterSeq,
        int take,
        CancellationToken cancellationToken = default)
    {
        var size = Math.Clamp(take, 1, 501);
        return await dbContext.ChangeLogs.AsNoTracking()
            .Where(c => c.LedgerId == ledgerId && c.Seq > afterSeq)
            .OrderBy(c => c.Seq)
            .Take(size)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);
    }
}