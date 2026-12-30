using Janus.Domain.Models.Core.Aggregate.Projects;
using Janus.Domain.Models.Core.Aggregate.Projects.Repository;
using Microsoft.EntityFrameworkCore;

namespace Janus.Infrastructure.Persistence.EF.DbContexts.Repositories;

internal sealed class LedgerProjectRepository(JanusDbContext dbContext) : ILedgerProjectRepository
{
    public async Task AddAsync(LedgerProject project, CancellationToken cancellationToken = default) =>
        await dbContext.LedgerProjects.AddAsync(project, cancellationToken).ConfigureAwait(false);

    public Task<LedgerProject?> GetByIdAsync(Guid ledgerId, Guid projectId, CancellationToken cancellationToken = default) =>
        dbContext.LedgerProjects.AsNoTracking()
            .FirstOrDefaultAsync(p => p.LedgerId == ledgerId && p.Id == projectId, cancellationToken);

    public Task<LedgerProject?> GetByIdForUpdateAsync(Guid ledgerId, Guid projectId, CancellationToken cancellationToken = default) =>
        dbContext.LedgerProjects.FirstOrDefaultAsync(p => p.LedgerId == ledgerId && p.Id == projectId, cancellationToken);

    public async Task<IReadOnlyList<LedgerProject>> ListAsync(Guid ledgerId, bool includeArchived, CancellationToken cancellationToken = default) =>
        await dbContext.LedgerProjects.AsNoTracking()
            .Where(p => p.LedgerId == ledgerId && (includeArchived || !p.IsArchived))
            .OrderBy(p => p.Name)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);
}