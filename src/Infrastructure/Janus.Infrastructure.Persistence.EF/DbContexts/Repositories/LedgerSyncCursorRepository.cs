using Janus.Domain.Models.Core.Aggregate.PlatformSync;
using Janus.Domain.Models.Core.Aggregate.PlatformSync.Repository;
using Microsoft.EntityFrameworkCore;

namespace Janus.Infrastructure.Persistence.EF.DbContexts.Repositories;

internal sealed class LedgerSyncCursorRepository(JanusDbContext dbContext) : ILedgerSyncCursorRepository
{
    public async Task<LedgerSyncCursor> GetOrCreateForUpdateAsync(Guid ledgerId, CancellationToken cancellationToken = default)
    {
        var row = await dbContext.LedgerSyncCursors
            .FirstOrDefaultAsync(c => c.LedgerId == ledgerId, cancellationToken)
            .ConfigureAwait(false);

        if (row is not null)
            return row;

        row = LedgerSyncCursor.Create(ledgerId);
        await dbContext.LedgerSyncCursors.AddAsync(row, cancellationToken).ConfigureAwait(false);
        return row;
    }
}