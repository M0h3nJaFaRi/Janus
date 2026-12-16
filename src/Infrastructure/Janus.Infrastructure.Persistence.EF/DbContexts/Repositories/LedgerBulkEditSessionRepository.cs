using Janus.Domain.Models.Core.Aggregate.BulkEdits;
using Janus.Domain.Models.Core.Aggregate.BulkEdits.Repository;
using Microsoft.EntityFrameworkCore;

namespace Janus.Infrastructure.Persistence.EF.DbContexts.Repositories;

internal sealed class LedgerBulkEditSessionRepository(JanusDbContext dbContext) : ILedgerBulkEditSessionRepository
{
    public async Task AddAsync(LedgerBulkEditSession session, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(session);
        await dbContext.LedgerBulkEditSessions.AddAsync(session, cancellationToken).ConfigureAwait(false);
    }

    public Task<LedgerBulkEditSession?> GetByIdempotencyAsync(Guid ledgerId, string idempotencyId, CancellationToken cancellationToken = default) =>
        dbContext.LedgerBulkEditSessions.AsNoTracking()
            .Include("_changes")
            .FirstOrDefaultAsync(s => s.LedgerId == ledgerId && s.IdempotencyId == idempotencyId, cancellationToken);

    public Task<LedgerBulkEditSession?> GetByIdForUpdateAsync(Guid ledgerId, Guid sessionId, CancellationToken cancellationToken = default) =>
        dbContext.LedgerBulkEditSessions
            .Include("_changes")
            .FirstOrDefaultAsync(s => s.LedgerId == ledgerId && s.Id == sessionId, cancellationToken);
}