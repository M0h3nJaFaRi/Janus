using Janus.Domain.Models.Core.Aggregate.Reporting;
using Janus.Domain.Models.Core.Aggregate.Reporting.Enums;
using Janus.Domain.Models.Core.Aggregate.Reporting.Repository;
using Microsoft.EntityFrameworkCore;

namespace Janus.Infrastructure.Persistence.EF.DbContexts.Repositories;

internal sealed class LedgerFinancialSummaryRepository(JanusDbContext dbContext) : ILedgerFinancialSummaryRepository
{
    public async Task<bool> TryAddAsync(LedgerFinancialSummary summary, CancellationToken cancellationToken = default)
    {
        var exists = await dbContext.LedgerFinancialSummaries.AsNoTracking()
            .AnyAsync(
                s => s.LedgerId == summary.LedgerId
                     && s.PeriodKind == summary.PeriodKind
                     && s.PeriodStartOn == summary.PeriodStartOn,
                cancellationToken)
            .ConfigureAwait(false);
        if (exists)
            return false;

        await dbContext.LedgerFinancialSummaries.AddAsync(summary, cancellationToken).ConfigureAwait(false);
        return true;
    }

    public Task<LedgerFinancialSummary?> GetAsync(
        Guid ledgerId,
        FinancialSummaryPeriodKind periodKind,
        DateOnly periodStartOn,
        CancellationToken cancellationToken = default) =>
        dbContext.LedgerFinancialSummaries.AsNoTracking()
            .FirstOrDefaultAsync(
                s => s.LedgerId == ledgerId && s.PeriodKind == periodKind && s.PeriodStartOn == periodStartOn,
                cancellationToken);

    public async Task<IReadOnlyList<LedgerFinancialSummary>> ListRecentAsync(
        Guid ledgerId,
        FinancialSummaryPeriodKind? periodKind,
        int take,
        CancellationToken cancellationToken = default) =>
        await dbContext.LedgerFinancialSummaries.AsNoTracking()
            .Where(s => s.LedgerId == ledgerId && (periodKind == null || s.PeriodKind == periodKind))
            .OrderByDescending(s => s.PeriodStartOn)
            .Take(take)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);

    public async Task<IReadOnlyList<Guid>> ListLedgerIdsAsync(CancellationToken cancellationToken = default) =>
        await dbContext.Ledgers.AsNoTracking()
            .Where(l => l.DeletedAt == null)
            .Select(l => l.Id)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);
}