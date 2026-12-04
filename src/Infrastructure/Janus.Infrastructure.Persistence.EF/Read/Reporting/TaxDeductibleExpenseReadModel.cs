using Janus.Application.Reporting.Ports;
using Janus.Domain.Models.Core.Aggregate.LedgerTransactions.Enums;
using Janus.Infrastructure.Persistence.EF.DbContexts;
using Microsoft.EntityFrameworkCore;

namespace Janus.Infrastructure.Persistence.EF.Read.Reporting;

/// <summary>RPT-07 read model.</summary>
public sealed class TaxDeductibleExpenseReadModel(JanusDbContext db) : ITaxDeductibleExpenseReadModel
{
    public async Task<IReadOnlyList<TaxDeductibleExpenseRow>> GetDeductibleExpensesAsync(
        Guid ledgerId,
        DateOnly fromOn,
        DateOnly toOn,
        string? currencyCode,
        CancellationToken cancellationToken)
    {
        var query =
            from link in db.LedgerTransactionTagLinks.AsNoTracking()
            join tag in db.TransactionTags.AsNoTracking() on link.TagId equals tag.Id
            join tx in db.LedgerTransactions.AsNoTracking() on link.LedgerTransactionId equals tx.Id
            where link.LedgerId == ledgerId
                  && tag.LedgerId == ledgerId
                  && tag.IsTaxDeductible
                  && tag.DeletedAt == null
                  && tx.Kind == LedgerTransactionKind.Expense
                  && tx.OccurredOn >= fromOn
                  && tx.OccurredOn <= toOn
                  && (currencyCode == null || tx.CurrencyCode == currencyCode)
            select new TaxDeductibleExpenseRow(
                tx.Id,
                tx.OccurredOn,
                tx.Amount,
                tx.CurrencyCode,
                tag.Id,
                tag.Name,
                tx.Memo);

        return await query
            .OrderBy(r => r.OccurredOn)
            .ThenBy(r => r.TagName)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);
    }
}