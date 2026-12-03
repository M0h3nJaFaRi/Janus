using Janus.Application.Budgeting.Ports;
using Janus.Domain.Models.Core.Aggregate.LedgerTransactions.Enums;
using Janus.Infrastructure.Persistence.EF.DbContexts;
using Microsoft.EntityFrameworkCore;

namespace Janus.Infrastructure.Persistence.EF.Read.Budgeting;

/// <summary>
/// EF read model for budget expense activity by category.
/// </summary>
public sealed class BudgetActivityReadModel(JanusDbContext db) : IBudgetActivityReadModel
{
    public async Task<IReadOnlyDictionary<Guid, decimal>> GetExpenseTotalsByCategoryAsync(
        Guid ledgerId,
        DateOnly fromInclusive,
        DateOnly toInclusive,
        CancellationToken cancellationToken = default)
    {
        var rows = await (
            from tx in db.LedgerTransactions.AsNoTracking()
            join split in db.LedgerTransactionCategorySplits.AsNoTracking()
                on tx.Id equals split.LedgerTransactionId
            where tx.LedgerId == ledgerId
                && tx.Kind == LedgerTransactionKind.Expense
                && tx.OccurredOn >= fromInclusive
                && tx.OccurredOn <= toInclusive
                && split.LedgerId == ledgerId
            group split by split.CategoryId into g
            select new { CategoryId = g.Key, Total = g.Sum(x => x.Amount) })
            .ToListAsync(cancellationToken);

        return rows.ToDictionary(r => r.CategoryId, r => r.Total);
    }
}