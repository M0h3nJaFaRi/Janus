using Janus.Domain.Models.Core.Aggregate.Ingestion;
using Janus.Domain.Models.Core.Aggregate.Ingestion.Repository;
using Microsoft.EntityFrameworkCore;

namespace Janus.Infrastructure.Persistence.EF.DbContexts.Repositories;

internal sealed class ReconciliationSessionRepository(JanusDbContext dbContext) : IReconciliationSessionRepository
{
    public Task<ReconciliationSession?> GetByIdAsync(Guid ledgerId, Guid sessionId, CancellationToken cancellationToken = default) =>
        dbContext.ReconciliationSessions.AsNoTracking()
            .Include("_lines")
            .FirstOrDefaultAsync(s => s.LedgerId == ledgerId && s.Id == sessionId, cancellationToken);

    public Task<ReconciliationSession?> GetByIdForUpdateAsync(Guid ledgerId, Guid sessionId, CancellationToken cancellationToken = default) =>
        dbContext.ReconciliationSessions
            .Include("_lines")
            .FirstOrDefaultAsync(s => s.LedgerId == ledgerId && s.Id == sessionId, cancellationToken);

    public async Task AddAsync(ReconciliationSession session, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(session);
        await dbContext.ReconciliationSessions.AddAsync(session, cancellationToken).ConfigureAwait(false);
    }
}