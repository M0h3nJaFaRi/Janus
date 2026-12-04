using Janus.Domain.Models.Core.Aggregate.Obligations;
using Janus.Domain.Models.Core.Aggregate.Obligations.Enums;
using Janus.Domain.Models.Core.Aggregate.Obligations.Repository;
using Microsoft.EntityFrameworkCore;

namespace Janus.Infrastructure.Persistence.EF.DbContexts.Repositories;

internal sealed class ObligationRepository(JanusDbContext dbContext) : IObligationRepository
{
    private IQueryable<Obligation> InstallmentPlans(Guid ledgerId) =>
        dbContext.Obligations
            .Where(o => o.LedgerId == ledgerId && o.Kind == ObligationKind.InstallmentPlan);

    public Task<Obligation?> GetInstallmentPlanByIdAsync(Guid ledgerId, Guid obligationId, CancellationToken cancellationToken = default) =>
        InstallmentPlans(ledgerId).AsNoTracking()
            .Include("_installments")
            .FirstOrDefaultAsync(o => o.Id == obligationId, cancellationToken);

    public Task<Obligation?> GetInstallmentPlanByIdForUpdateAsync(Guid ledgerId, Guid obligationId, CancellationToken cancellationToken = default) =>
        InstallmentPlans(ledgerId)
            .Include("_installments")
            .FirstOrDefaultAsync(o => o.Id == obligationId, cancellationToken);

    public async Task<IReadOnlyList<Obligation>> ListInstallmentPlansAsync(Guid ledgerId, CancellationToken cancellationToken = default) =>
        await InstallmentPlans(ledgerId).AsNoTracking()
            .Include("_installments")
            .OrderBy(o => o.Title)
            .ToListAsync(cancellationToken);

    public async Task AddAsync(Obligation obligation, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(obligation);
        await dbContext.Obligations.AddAsync(obligation, cancellationToken);
    }
}