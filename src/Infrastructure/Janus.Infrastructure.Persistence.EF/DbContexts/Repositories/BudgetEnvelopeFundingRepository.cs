using Janus.Domain.Models.Core.Aggregate.BudgetEnvelopes;
using Janus.Domain.Models.Core.Aggregate.BudgetEnvelopes.Repository;
using Microsoft.EntityFrameworkCore;

namespace Janus.Infrastructure.Persistence.EF.DbContexts.Repositories;

internal sealed class BudgetEnvelopeFundingRepository(JanusDbContext dbContext) : IBudgetEnvelopeFundingRepository
{
    public Task<BudgetEnvelopeFunding?> GetForPeriodAndEnvelopeForUpdateAsync(
        Guid ledgerId,
        Guid budgetPeriodId,
        Guid budgetEnvelopeId,
        CancellationToken cancellationToken = default) =>
        dbContext.BudgetEnvelopeFundings.FirstOrDefaultAsync(
            f => f.LedgerId == ledgerId && f.BudgetPeriodId == budgetPeriodId && f.BudgetEnvelopeId == budgetEnvelopeId,
            cancellationToken);

    public async Task<IReadOnlyList<BudgetEnvelopeFunding>> ListForPeriodAsync(
        Guid ledgerId,
        Guid budgetPeriodId,
        CancellationToken cancellationToken = default) =>
        await dbContext.BudgetEnvelopeFundings.AsNoTracking()
            .Where(f => f.LedgerId == ledgerId && f.BudgetPeriodId == budgetPeriodId)
            .ToListAsync(cancellationToken);

    public async Task AddAsync(BudgetEnvelopeFunding funding, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(funding);
        await dbContext.BudgetEnvelopeFundings.AddAsync(funding, cancellationToken);
    }
}