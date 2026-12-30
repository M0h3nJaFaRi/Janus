using Janus.Application.Planning.Ports;
using Janus.Domain.Models.Core.Aggregate.LedgerTransactions.Enums;
using Janus.Domain.Models.Core.Services;
using Janus.Infrastructure.Persistence.EF.DbContexts;
using Microsoft.EntityFrameworkCore;

namespace Janus.Infrastructure.Persistence.EF.Read.Planning;

internal sealed class PlanningInsightsReadModel(JanusDbContext db) : IPlanningInsightsReadModel
{
    public async Task<decimal> GetProjectExpenseTotalAsync(Guid ledgerId, Guid projectId, CancellationToken cancellationToken) =>
        await db.LedgerTransactions.AsNoTracking()
            .Where(t => t.LedgerId == ledgerId && t.ProjectId == projectId && t.Kind == LedgerTransactionKind.Expense)
            .SumAsync(t => t.Amount, cancellationToken)
            .ConfigureAwait(false);

    public async Task<(IReadOnlyList<AgeOfMoneyCalculator.Flow> Inflows, IReadOnlyList<AgeOfMoneyCalculator.Flow> Outflows)> ListCashFlowsAsync(
        Guid ledgerId,
        DateOnly fromInclusive,
        DateOnly toInclusive,
        CancellationToken cancellationToken)
    {
        var rows = await db.LedgerTransactions.AsNoTracking()
            .Where(t => t.LedgerId == ledgerId && t.OccurredOn >= fromInclusive && t.OccurredOn <= toInclusive)
            .Select(t => new { t.Kind, t.OccurredOn, t.Amount })
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);

        var inflows = rows
            .Where(r => r.Kind == LedgerTransactionKind.Income)
            .Select(r => new AgeOfMoneyCalculator.Flow(r.OccurredOn, r.Amount))
            .ToList();
        var outflows = rows
            .Where(r => r.Kind == LedgerTransactionKind.Expense)
            .Select(r => new AgeOfMoneyCalculator.Flow(r.OccurredOn, r.Amount))
            .ToList();
        return (inflows, outflows);
    }

    public async Task<(decimal Income, decimal Expense)> GetPeriodTotalsAsync(
        Guid ledgerId,
        DateOnly fromInclusive,
        DateOnly toInclusive,
        CancellationToken cancellationToken)
    {
        var rows = await db.LedgerTransactions.AsNoTracking()
            .Where(t => t.LedgerId == ledgerId && t.OccurredOn >= fromInclusive && t.OccurredOn <= toInclusive)
            .GroupBy(t => t.Kind)
            .Select(g => new { g.Key, Total = g.Sum(x => x.Amount) })
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);

        var income = rows.FirstOrDefault(r => r.Key == LedgerTransactionKind.Income)?.Total ?? 0m;
        var expense = rows.FirstOrDefault(r => r.Key == LedgerTransactionKind.Expense)?.Total ?? 0m;
        return (income, expense);
    }
}