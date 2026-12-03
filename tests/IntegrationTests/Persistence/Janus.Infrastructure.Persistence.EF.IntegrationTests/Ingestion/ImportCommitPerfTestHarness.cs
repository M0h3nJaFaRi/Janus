using Janus.Application.Contracts.Ingestion;
using Janus.Application.Contracts.Ingestion.CommitImport;
using Janus.Application.Contracts.Ingestion.Enums;
using Janus.Application.Ingestion;
using Janus.Application.Ingestion.Commands;
using Janus.Application.LedgerTransactions;
using Janus.Domain.Models.Core.Aggregate.Accounts;
using Janus.Domain.Models.Core.Aggregate.Accounts.Enums;
using Janus.Domain.Models.Core.Aggregate.Ledgers;
using Janus.Domain.Models.Core.Aggregate.Ledgers.ValueObjects;
using Janus.Infrastructure.Ingestion;
using Janus.Infrastructure.Persistence.EF.DbContexts;
using Janus.Infrastructure.Persistence.EF.DbContexts.Repositories;
using Janus.Infrastructure.Persistence.EF.UnitOfWorks;
using Microsoft.EntityFrameworkCore;

namespace Janus.Infrastructure.Persistence.EF.IntegrationTests.Ingestion;

internal static class ImportCommitPerfTestHarness
{
    internal sealed record LedgerSeed(
        Guid LedgerId,
        ulong LiquidAccountId,
        ulong IncomeAccountId,
        ulong ExpenseAccountId);

    internal static async Task<LedgerSeed> SeedLedgerWithAccountsAsync(JanusDbContext context, CancellationToken cancellationToken)
    {
        var ledgerId = Guid.CreateVersion7();
        var ledger = Ledger.Create(ledgerId, LedgerName.Create("M1-T9 Import Perf"));
        context.Ledgers.Add(ledger);

        var liquid = Account.Create(
            ledgerId, "Cash", AccountType.Asset, "IRR", liquidKind: LiquidAccountKind.Cash);
        var income = Account.Create(ledgerId, "Income", AccountType.Income, "IRR");
        var expense = Account.Create(ledgerId, "Expense", AccountType.Expense, "IRR");

        context.Accounts.AddRange(liquid, income, expense);
        await context.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        return new LedgerSeed(ledgerId, liquid.Id, income.Id, expense.Id);
    }

    internal static CommitLedgerImportCommandHandler CreateCommitHandler(JanusDbContext context)
    {
        var parser = new LedgerImportRowParser(new SpreadsheetTabularReader());
        var unitOfWork = new JanusUnitOfWork(new EfUnitOfWork<JanusDbContext>(context));

        var monthLock = new MonthLockPostingGuard(
            new BudgetPeriodRepository(context),
            new BudgetMonthLockRepository(context));

        return new CommitLedgerImportCommandHandler(
            parser,
            monthLock,
            new LedgerRepository(context),
            new AccountRepository(context),
            new JournalEntryRepository(context),
            new LedgerTransactionRepository(context),
            new ImportRowFingerprintRepository(context),
            new TransactionCategoryRepository(context),
            new LedgerTransactionClassificationRepository(context),
            unitOfWork);
    }

    internal static CommitLedgerImportCommand BuildCommitCommand(LedgerSeed seed, byte[] fileContent) =>
        new(
            seed.LedgerId,
            ImportFileFormatApi.Csv,
            new ImportColumnMappingDto("Date", "Amount", "Memo", null, null, null),
            fileContent,
            "IRR",
            AmountIsToman: true,
            seed.LiquidAccountId,
            seed.IncomeAccountId,
            seed.ExpenseAccountId,
            Guid.CreateVersion7());

    internal static async Task<int> CountLedgerTransactionsAsync(
        MySqlContainerFixture fixture,
        Guid ledgerId,
        CancellationToken cancellationToken)
    {
        await using var context = fixture.CreateContext(ledgerId);
        return await context.LedgerTransactions
            .AsNoTracking()
            .CountAsync(cancellationToken)
            .ConfigureAwait(false);
    }
}