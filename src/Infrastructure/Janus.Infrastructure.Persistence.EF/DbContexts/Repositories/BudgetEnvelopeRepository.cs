using Janus.Domain.Models.Core.Aggregate.BudgetEnvelopes;
using Janus.Domain.Models.Core.Aggregate.BudgetEnvelopes.Repository;
using Microsoft.EntityFrameworkCore;

namespace Janus.Infrastructure.Persistence.EF.DbContexts.Repositories;

internal sealed class BudgetEnvelopeRepository(JanusDbContext dbContext) : IBudgetEnvelopeRepository
{
    public Task<BudgetEnvelope?> GetByIdAsync(Guid ledgerId, Guid envelopeId, CancellationToken cancellationToken = default) =>
        dbContext.BudgetEnvelopes.AsNoTracking()
            .FirstOrDefaultAsync(e => e.LedgerId == ledgerId && e.Id == envelopeId, cancellationToken);

    public Task<BudgetEnvelope?> GetByIdForUpdateAsync(Guid ledgerId, Guid envelopeId, CancellationToken cancellationToken = default) =>
        dbContext.BudgetEnvelopes.FirstOrDefaultAsync(e => e.LedgerId == ledgerId && e.Id == envelopeId, cancellationToken);

    public Task<BudgetEnvelope?> GetByNameAsync(Guid ledgerId, string name, CancellationToken cancellationToken = default)
    {
        var normalized = name.Trim();
        return dbContext.BudgetEnvelopes.AsNoTracking()
            .FirstOrDefaultAsync(e => e.LedgerId == ledgerId && e.Name == normalized, cancellationToken);
    }

    public async Task<IReadOnlyList<BudgetEnvelope>> ListForLedgerAsync(Guid ledgerId, CancellationToken cancellationToken = default) =>
        await dbContext.BudgetEnvelopes.AsNoTracking()
            .Where(e => e.LedgerId == ledgerId)
            .OrderBy(e => e.SortOrder)
            .ThenBy(e => e.Name)
            .ToListAsync(cancellationToken);

    public async Task AddAsync(BudgetEnvelope envelope, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(envelope);
        await dbContext.BudgetEnvelopes.AddAsync(envelope, cancellationToken);
    }
}