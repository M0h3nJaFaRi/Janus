using Janus.Application.Reporting.Ports;
using Janus.Infrastructure.Persistence.EF.DbContexts;
using Microsoft.EntityFrameworkCore;

namespace Janus.Infrastructure.Persistence.EF.Read.Reporting;

/// <summary>EF read model for RPT-03 planned budget totals per period.</summary>
public sealed class BudgetPeriodComparisonReadModel(JanusDbContext db) : IBudgetPeriodComparisonReadModel
{
    public async Task<IReadOnlyDictionary<Guid, decimal>> GetEffectivePlannedBudgetTotalsAsync(
        Guid ledgerId,
        IReadOnlyList<Guid> periodIds,
        string? currencyCode,
        CancellationToken cancellationToken)
    {
        if (periodIds.Count == 0)
            return new Dictionary<Guid, decimal>();

        var rows = await db.BudgetCategoryAllocations.AsNoTracking()
            .Where(a => a.LedgerId == ledgerId && periodIds.Contains(a.BudgetPeriodId))
            .Where(a => currencyCode == null || a.CurrencyCode == currencyCode)
            .GroupBy(a => a.BudgetPeriodId)
            .Select(g => new
            {
                PeriodId = g.Key,
                Total = g.Sum(x => x.PlannedAmount + x.RolloverCarryIn),
            })
            .ToListAsync(cancellationToken);

        return rows.ToDictionary(r => r.PeriodId, r => r.Total);
    }
}