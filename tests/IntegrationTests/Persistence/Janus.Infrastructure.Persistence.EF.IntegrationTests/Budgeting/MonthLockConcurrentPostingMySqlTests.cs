using Janus.Application.LedgerTransactions;
using Janus.Domain.Models.Core.Aggregate.Accounts;
using Janus.Domain.Models.Core.Aggregate.Accounts.Enums;
using Janus.Domain.Models.Core.Aggregate.BudgetMonthLocks;
using Janus.Domain.Models.Core.Aggregate.BudgetPeriods;
using Janus.Domain.Models.Core.Aggregate.Ledgers;
using Janus.Domain.Models.Core.Aggregate.Ledgers.ValueObjects;
using Janus.Domain.Models.Core.Aggregate.LedgerTransactions;
using Janus.Domain.Models.Core.Aggregate.LedgerTransactions.Enums;
using Janus.Domain.Models.Core.Services;
using Janus.Infrastructure.Persistence.EF.DbContexts.Repositories;
using Microsoft.EntityFrameworkCore;
using Janus.Infrastructure.Persistence.EF.IntegrationTests;

namespace Janus.Infrastructure.Persistence.EF.IntegrationTests.Budgeting;

[Collection(MySqlIntegrationTestCollection.Name)]
public sealed class MonthLockConcurrentPostingMySqlTests(MySqlContainerFixture fixture)
{
    [RequiresDockerFact]
    public async Task Locked_period_rejects_all_concurrent_posting_checks()
    {
        if (!fixture.IsAvailable)
            return;

        var ledgerId = Guid.CreateVersion7();
        var period = BudgetPeriod.CreateJalaliMonth(Guid.CreateVersion7(), ledgerId, 1403, 6);
        var monthLock = BudgetMonthLock.CreateOpen(Guid.CreateVersion7(), ledgerId, period.Id);
        monthLock.Lock();

        await using (var seed = fixture.CreateContext(null))
        {
            seed.Ledgers.Add(Ledger.Create(ledgerId, LedgerName.Create("Lock Concurrency")));
            seed.BudgetPeriods.Add(period);
            seed.BudgetMonthLocks.Add(monthLock);
            await seed.SaveChangesAsync();
        }

        var tasks = Enumerable.Range(0, 32).Select(_ => Task.Run(async () =>
        {
            await using var ctx = fixture.CreateContext(ledgerId);
            var guard = new MonthLockPostingGuard(
                new BudgetPeriodRepository(ctx),
                new BudgetMonthLockRepository(ctx));

            try
            {
                await guard.EnsureAllowsPostingAsync(ledgerId, period.StartOn, CancellationToken.None);
                return false;
            }
            catch (InvalidOperationException ex) when (ex.Message.Contains("locked", StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
        }));

        var results = await Task.WhenAll(tasks);
        Assert.All(results, r => Assert.True(r));
    }

    [RequiresDockerFact]
    public async Task Unlocked_period_allows_concurrent_persisted_postings_without_lost_rows()
    {
        if (!fixture.IsAvailable)
            return;

        var ledgerId = Guid.CreateVersion7();
        var period = BudgetPeriod.CreateJalaliMonth(Guid.CreateVersion7(), ledgerId, 1403, 7);
        var monthLock = BudgetMonthLock.CreateOpen(Guid.CreateVersion7(), ledgerId, period.Id);
        await using (var seed = fixture.CreateContext(null))
        {
            seed.Ledgers.Add(Ledger.Create(ledgerId, LedgerName.Create("Open Concurrency")));
            seed.BudgetPeriods.Add(period);
            seed.BudgetMonthLocks.Add(monthLock);
            seed.Accounts.Add(Account.Create(ledgerId, "Cash", AccountType.Asset, "IRR", liquidKind: LiquidAccountKind.Cash));
            seed.Accounts.Add(Account.Create(ledgerId, "Food", AccountType.Expense, "IRR"));
            await seed.SaveChangesAsync();
        }

        ulong cashId;
        ulong expenseId;
        await using (var load = fixture.CreateContext(ledgerId))
        {
            var accounts = load.Accounts.Where(a => a.LedgerId == ledgerId).OrderBy(a => a.Name).ToList();
            cashId = accounts[0].Id;
            expenseId = accounts[1].Id;
        }

        var guardChecks = Enumerable.Range(0, 16).Select(_ => Task.Run(async () =>
        {
            await using var ctx = fixture.CreateContext(ledgerId);
            var guard = new MonthLockPostingGuard(
                new BudgetPeriodRepository(ctx),
                new BudgetMonthLockRepository(ctx));
            await guard.EnsureAllowsPostingAsync(ledgerId, period.StartOn, CancellationToken.None);
            return true;
        }));
        Assert.All(await Task.WhenAll(guardChecks), x => Assert.True(x));

        var insertTasks = Enumerable.Range(0, 12).Select(i => Task.Run(async () =>
        {
            await using var ctx = fixture.CreateContext(ledgerId);
            var cash = await ctx.Accounts.SingleAsync(a => a.Id == cashId);
            var expense = await ctx.Accounts.SingleAsync(a => a.Id == expenseId);
            var at = DateTimeOffset.UtcNow;
            var posting = SimpleLedgerPosting.PostExpense(
                Guid.CreateVersion7(),
                ledgerId,
                cash,
                expense,
                10m,
                "IRR",
                period.StartOn,
                $"parallel-{i}",
                actor: null,
                atUtc: at);

            var txn = LedgerTransaction.Create(
                Guid.CreateVersion7(),
                ledgerId,
                LedgerTransactionKind.Expense,
                posting.Entry.Id,
                period.StartOn,
                posting.Amount,
                posting.CurrencyCode,
                posting.PrimaryAccountId,
                posting.CounterAccountId,
                $"parallel-{i}",
                createdBy: null);

            ctx.JournalEntries.Add(posting.Entry);
            ctx.LedgerTransactions.Add(txn);
            await ctx.SaveChangesAsync();
            return txn.Id;
        }));

        var ids = await Task.WhenAll(insertTasks);
        Assert.Equal(12, ids.Distinct().Count());

        await using var verify = fixture.CreateContext(ledgerId);
        var count = verify.LedgerTransactions.Count(t => t.LedgerId == ledgerId);
        Assert.Equal(12, count);
    }

    [RequiresDockerFact]
    public async Task Concurrent_lock_attempts_leave_single_locked_row()
    {
        if (!fixture.IsAvailable)
            return;

        var ledgerId = Guid.CreateVersion7();
        var period = BudgetPeriod.CreateJalaliMonth(Guid.CreateVersion7(), ledgerId, 1403, 8);
        var openLock = BudgetMonthLock.CreateOpen(Guid.CreateVersion7(), ledgerId, period.Id);

        await using (var seed = fixture.CreateContext(null))
        {
            seed.Ledgers.Add(Ledger.Create(ledgerId, LedgerName.Create("Lock race")));
            seed.BudgetPeriods.Add(period);
            seed.BudgetMonthLocks.Add(openLock);
            await seed.SaveChangesAsync();
        }

        async Task<bool> TryLockOnceAsync()
        {
            await using var ctx = fixture.CreateContext(ledgerId);
            var repo = new BudgetMonthLockRepository(ctx);
            var row = await repo.GetForUpdateByPeriodIdAsync(ledgerId, period.Id, CancellationToken.None)
                ?? throw new InvalidOperationException("Lock row missing.");

            try
            {
                row.Lock();
                await ctx.SaveChangesAsync();
                return true;
            }
            catch (InvalidOperationException ex) when (ex.Message.Contains("already locked", StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }
            catch (DbUpdateConcurrencyException)
            {
                return false;
            }
        }

        var outcomes = await Task.WhenAll(Enumerable.Range(0, 8).Select(_ => TryLockOnceAsync()));
        Assert.Equal(1, outcomes.Count(x => x));

        await using var verify = fixture.CreateContext(ledgerId);
        var locks = verify.BudgetMonthLocks.Where(l => l.LedgerId == ledgerId).ToList();
        Assert.Single(locks);
        Assert.True(locks[0].BlocksPostings);
    }
}