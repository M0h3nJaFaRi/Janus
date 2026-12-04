using Janus.Application.Obligations.Ports;
using Janus.Domain.Models.Core.Aggregate.Accounts.Enums;
using Janus.Domain.Models.Core.Services;
using Janus.Domain.Models.Core.Aggregate.JournalEntries.Enums;
using Janus.Domain.Models.Core.Aggregate.LedgerRecurringRules.Enums;
using Janus.Domain.Models.Core.Aggregate.LedgerTransactions.Enums;
using Janus.Infrastructure.Persistence.EF.DbContexts;
using Microsoft.EntityFrameworkCore;

namespace Janus.Infrastructure.Persistence.EF.Read.Obligations;

/// <summary>EF read model for forecast opening balance and probable sources.</summary>
public sealed class CashFlowForecastReadModel(JanusDbContext db) : ICashFlowForecastReadModel
{
    public async Task<decimal> GetOpeningLiquidBalanceFunctionalAsync(Guid ledgerId, CancellationToken cancellationToken)
    {
        var liquidAccounts = await db.Accounts.AsNoTracking()
            .Where(a => a.LedgerId == ledgerId
                && a.Type == AccountType.Asset
                && a.LiquidKind != null
                && a.DeletedAt == null)
            .ToListAsync(cancellationToken);

        var liquidAccountIds = liquidAccounts
            .Where(AccountBudgetParticipationDefaults.ContributesToBudgetCashPool)
            .Select(a => a.Id)
            .ToList();

        if (liquidAccountIds.Count == 0)
            return 0m;

        var balance = await (
            from line in db.JournalLines.AsNoTracking()
            join entry in db.JournalEntries.AsNoTracking() on line.JournalEntryId equals entry.Id
            where entry.LedgerId == ledgerId
                  && entry.Status == JournalEntryStatus.Posted
                  && liquidAccountIds.Contains(line.AccountId)
            select line.FunctionalAmount ?? line.SignedAmount).SumAsync(cancellationToken);

        return balance;
    }

    public async Task<IReadOnlyList<RecurringForecastRow>> ListPendingRecurringAsync(
        Guid ledgerId,
        DateOnly fromOn,
        DateOnly toOn,
        CancellationToken cancellationToken)
    {
        var liquidAccounts = await db.Accounts.AsNoTracking()
            .Where(a => a.LedgerId == ledgerId && a.LiquidKind != null && a.DeletedAt == null)
            .Select(a => a.Id)
            .ToListAsync(cancellationToken);
        var liquidSet = liquidAccounts.ToHashSet();

        var rows = await (
            from occurrence in db.LedgerRecurringOccurrences.AsNoTracking()
            join rule in db.LedgerRecurringRules.AsNoTracking() on occurrence.RuleId equals rule.Id
            where occurrence.LedgerId == ledgerId
                  && rule.LedgerId == ledgerId
                  && occurrence.Status == LedgerRecurringOccurrenceStatus.Pending
                  && rule.Status == LedgerRecurringRuleStatus.Active
                  && occurrence.ScheduledOn >= fromOn
                  && occurrence.ScheduledOn <= toOn
            select new
            {
                OccurrenceId = occurrence.Id,
                RuleId = rule.Id,
                rule.Name,
                rule.TransactionKind,
                occurrence.ScheduledOn,
                Amount = occurrence.AmountOverride ?? rule.Amount,
                rule.CurrencyCode,
                rule.PrimaryAccountId,
                rule.CounterAccountId,
                rule.ExchangeRate,
            }).ToListAsync(cancellationToken);

        return rows.ConvertAll(r => new RecurringForecastRow(
            r.OccurrenceId,
            r.RuleId,
            r.Name,
            r.TransactionKind,
            r.ScheduledOn,
            r.Amount,
            r.CurrencyCode,
            r.PrimaryAccountId,
            r.CounterAccountId,
            r.ExchangeRate,
            liquidSet.Contains(r.PrimaryAccountId),
            liquidSet.Contains(r.CounterAccountId)));
    }

    public async Task<IReadOnlyList<BudgetOverlayRow>> ListBudgetOverlayOutflowsAsync(
        Guid ledgerId,
        DateOnly fromOn,
        DateOnly toOn,
        CancellationToken cancellationToken)
    {
        var periods = await db.BudgetPeriods.AsNoTracking()
            .Where(p => p.LedgerId == ledgerId && p.EndOn >= fromOn && p.EndOn <= toOn)
            .Select(p => new { p.Id, p.EndOn })
            .ToListAsync(cancellationToken);

        if (periods.Count == 0)
            return [];

        var periodIds = periods.Select(p => p.Id).ToList();
        var totals = await db.BudgetCategoryAllocations.AsNoTracking()
            .Where(a => a.LedgerId == ledgerId && periodIds.Contains(a.BudgetPeriodId))
            .GroupBy(a => new { a.BudgetPeriodId, a.CurrencyCode })
            .Select(g => new
            {
                g.Key.BudgetPeriodId,
                g.Key.CurrencyCode,
                Total = g.Sum(x => x.PlannedAmount + x.RolloverCarryIn),
            })
            .ToListAsync(cancellationToken);

        var endByPeriod = periods.ToDictionary(p => p.Id, p => p.EndOn);
        return totals
            .Where(t => t.Total > 0m)
            .Select(t => new BudgetOverlayRow(
                t.BudgetPeriodId,
                endByPeriod[t.BudgetPeriodId],
                t.Total,
                t.CurrencyCode))
            .ToList();
    }
}