using Janus.Application.Reporting.Ports;
using Janus.Infrastructure.Persistence.EF.DbContexts;
using Microsoft.EntityFrameworkCore;

namespace Janus.Infrastructure.Persistence.EF.Read.Reporting;

internal sealed class LedgerIdEnumerator(JanusDbContext db) : ILedgerIdEnumerator
{
    public async Task<IReadOnlyList<Guid>> ListLedgerIdsAsync(CancellationToken cancellationToken) =>
        await db.Ledgers.AsNoTracking()
            .Select(l => l.Id)
            .ToListAsync(cancellationToken);
}