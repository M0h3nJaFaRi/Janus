using Janus.Application.Reporting.Ports;
using Janus.Domain.Models.Core.Aggregate.LedgerTransactions.Enums;
using Janus.Infrastructure.Persistence.EF.DbContexts;
using Microsoft.EntityFrameworkCore;

namespace Janus.Infrastructure.Persistence.EF.Read.Reporting;

/// <summary>EF read model for expense/income reports.</summary>
public sealed class LedgerReportReadModel(JanusDbContext db) : ILedgerReportReadModel
{
    public async Task<IReadOnlyList<ExpenseAllocationRow>> GetExpenseAllocationsAsync(
        Guid ledgerId,
        DateOnly from,
        DateOnly to,
        string? currencyCode,
        CancellationToken cancellationToken)
    {
        var expenses = await db.LedgerTransactions.AsNoTracking()
            .Where(t => t.LedgerId == ledgerId
                && t.Kind == LedgerTransactionKind.Expense
                && t.OccurredOn >= from
                && t.OccurredOn <= to
                && (currencyCode == null || t.CurrencyCode == currencyCode))
            .Select(t => new { t.Id, t.OccurredOn, t.Amount, t.CurrencyCode })
            .ToListAsync(cancellationToken);

        if (expenses.Count == 0)
            return [];

        var expenseIds = expenses.Select(e => e.Id).ToList();

        var splits = await (
            from split in db.LedgerTransactionCategorySplits.AsNoTracking()
            join category in db.TransactionCategories.AsNoTracking()
                on split.CategoryId equals category.Id
            where split.LedgerId == ledgerId && expenseIds.Contains(split.LedgerTransactionId)
            select new
            {
                split.LedgerTransactionId,
                split.CategoryId,
                category.Name,
                split.Amount,
            }).ToListAsync(cancellationToken);

        var splitsByTransaction = splits
            .GroupBy(s => s.LedgerTransactionId)
            .ToDictionary(g => g.Key, g => g.ToList());

        var rows = new List<ExpenseAllocationRow>();
        foreach (var expense in expenses)
        {
            if (splitsByTransaction.TryGetValue(expense.Id, out var txSplits) && txSplits.Count > 0)
            {
                foreach (var split in txSplits)
                {
                    rows.Add(new ExpenseAllocationRow(
                        expense.Id,
                        expense.OccurredOn,
                        split.Amount,
                        expense.CurrencyCode,
                        split.CategoryId,
                        split.Name));
                }

                continue;
            }

            rows.Add(new ExpenseAllocationRow(
                expense.Id,
                expense.OccurredOn,
                expense.Amount,
                expense.CurrencyCode,
                null,
                null));
        }

        return rows;
    }

    public async Task<IReadOnlyList<IncomeExpenseMovementRow>> GetIncomeExpenseMovementsAsync(
        Guid ledgerId,
        DateOnly from,
        DateOnly to,
        string? currencyCode,
        CancellationToken cancellationToken) =>
        await db.LedgerTransactions.AsNoTracking()
            .Where(t => t.LedgerId == ledgerId
                && (t.Kind == LedgerTransactionKind.Income || t.Kind == LedgerTransactionKind.Expense)
                && t.OccurredOn >= from
                && t.OccurredOn <= to
                && (currencyCode == null || t.CurrencyCode == currencyCode))
            .Select(t => new IncomeExpenseMovementRow(
                t.OccurredOn,
                t.Amount,
                t.CurrencyCode,
                t.Kind == LedgerTransactionKind.Income))
            .ToListAsync(cancellationToken);
}