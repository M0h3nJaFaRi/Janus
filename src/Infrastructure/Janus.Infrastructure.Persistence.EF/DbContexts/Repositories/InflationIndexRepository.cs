using Janus.Domain.Models.Core.Aggregate.MarketQuotes;
using Janus.Domain.Models.Core.Aggregate.MarketQuotes.Repository;
using Microsoft.EntityFrameworkCore;

namespace Janus.Infrastructure.Persistence.EF.DbContexts.Repositories;

internal sealed class InflationIndexRepository(JanusDbContext dbContext) : IInflationIndexRepository
{
    public async Task AddAsync(InflationIndexPoint point, CancellationToken cancellationToken = default)
    {
        await dbContext.InflationIndexPoints.AddAsync(point, cancellationToken).ConfigureAwait(false);
    }

    public async Task<IReadOnlyList<InflationIndexPoint>> ListCandidatesAsync(
        Guid? ledgerId,
        CancellationToken cancellationToken = default) =>
        await dbContext.InflationIndexPoints.AsNoTracking()
            .Where(p => p.DeletedAt == null && (p.LedgerId == null || p.LedgerId == ledgerId))
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);
}