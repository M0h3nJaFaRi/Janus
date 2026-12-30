using Janus.Application.Assets.Ports;
using Janus.Domain.Models.Core.Aggregate.Assets.Enums;
using Janus.Domain.Models.Core.Aggregate.LedgerTransactions.Enums;
using Janus.Infrastructure.Persistence.EF.DbContexts;
using Microsoft.EntityFrameworkCore;
using static Janus.Application.Assets.Ports.IInvestmentAnalyticsReadModel;

namespace Janus.Infrastructure.Persistence.EF.Read.Assets;

public sealed class InvestmentAnalyticsReadModel(JanusDbContext db) : IInvestmentAnalyticsReadModel
{
    public async Task<IReadOnlyList<PortfolioDepositInterestRow>> ListPostedDepositInterestAsync(
        Guid ledgerId,
        DateOnly fromOn,
        DateOnly toOn,
        CancellationToken cancellationToken)
    {
        var rows = await (
            from accrual in db.AssetDepositInterestAccruals.AsNoTracking()
            join asset in db.Assets.AsNoTracking() on accrual.AssetId equals asset.Id
            where accrual.LedgerId == ledgerId
                  && asset.LedgerId == ledgerId
                  && accrual.Status == AssetDepositInterestAccrualStatus.Posted
                  && accrual.PeriodEndOn >= fromOn
                  && accrual.PeriodEndOn <= toOn
            orderby accrual.PeriodEndOn, asset.Name
            select new PortfolioDepositInterestRow(
                asset.Id,
                asset.Name,
                accrual.PeriodEndOn,
                accrual.InterestAmount,
                accrual.CurrencyCode)).ToListAsync(cancellationToken);

        return rows;
    }

    public async Task<IReadOnlyList<PortfolioDividendIncomeRow>> ListDividendIncomeAsync(
        Guid ledgerId,
        DateOnly fromOn,
        DateOnly toOn,
        IReadOnlyList<Guid>? categoryIds,
        CancellationToken cancellationToken)
    {
        if (categoryIds is null || categoryIds.Count == 0)
            return [];

        var categorySet = categoryIds.ToHashSet();

        var incomes = await db.LedgerTransactions.AsNoTracking()
            .Where(t => t.LedgerId == ledgerId
                        && t.Kind == LedgerTransactionKind.Income
                        && t.OccurredOn >= fromOn
                        && t.OccurredOn <= toOn)
            .Select(t => new { t.Id, t.OccurredOn, t.Amount, t.CurrencyCode })
            .ToListAsync(cancellationToken);

        if (incomes.Count == 0)
            return [];

        var incomeIds = incomes.Select(i => i.Id).ToList();
        var splits = await (
            from split in db.LedgerTransactionCategorySplits.AsNoTracking()
            join category in db.TransactionCategories.AsNoTracking() on split.CategoryId equals category.Id
            where split.LedgerId == ledgerId
                  && incomeIds.Contains(split.LedgerTransactionId)
                  && categorySet.Contains(split.CategoryId)
            select new
            {
                split.LedgerTransactionId,
                split.CategoryId,
                category.Name,
                split.Amount,
            }).ToListAsync(cancellationToken);

        var splitsByTx = splits.GroupBy(s => s.LedgerTransactionId).ToDictionary(g => g.Key, g => g.ToList());
        var rows = new List<PortfolioDividendIncomeRow>();

        foreach (var income in incomes)
        {
            if (!splitsByTx.TryGetValue(income.Id, out var txSplits))
                continue;

            foreach (var split in txSplits)
            {
                rows.Add(new PortfolioDividendIncomeRow(
                    split.CategoryId,
                    split.Name,
                    income.OccurredOn,
                    split.Amount,
                    income.CurrencyCode));
            }
        }

        return rows;
    }
}