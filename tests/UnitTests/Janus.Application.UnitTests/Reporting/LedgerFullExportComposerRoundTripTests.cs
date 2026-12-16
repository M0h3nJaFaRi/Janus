using Janus.Application.Reporting;
using Janus.Domain.Models.Core.Aggregate.Accounts;
using Janus.Domain.Models.Core.Aggregate.Accounts.Enums;
using Janus.Domain.Models.Core.Aggregate.Categories;
using Janus.Domain.Models.Core.Aggregate.LedgerTransactions;
using Janus.Domain.Models.Core.Aggregate.LedgerTransactions.Enums;
using Janus.Domain.Models.Core.Aggregate.LedgerTransactions.Repository;
using Janus.Domain.Models.Core.Aggregate.Ledgers.Repository;
using Janus.Domain.Models.Core.Aggregate.Ledgers.ValueObjects;
using LedgerEntity = Janus.Domain.Models.Core.Aggregate.Ledgers.Ledger;
using Janus.Domain.Models.Core.Aggregate.Tags;
using System.Text.Json;

namespace Janus.Application.UnitTests.Reporting;

public sealed class LedgerFullExportComposerRoundTripTests
{
  private static readonly Guid LedgerId = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa");

    [Fact]
    public async Task ComposeAsync_serializes_round_trip_ledger_snapshot()
    {
        var ledger = LedgerEntity.Create(LedgerId, LedgerName.Create("Personal"), "IRR");
        var account = Account.Create(LedgerId, "Cash", AccountType.Asset, "IRR", liquidKind: LiquidAccountKind.Cash);
        var category = TransactionCategory.Create(Guid.NewGuid(), LedgerId, "Food");
        var tag = TransactionTag.Create(Guid.NewGuid(), LedgerId, "trip");
        var transaction = LedgerTransaction.Create(
            Guid.NewGuid(),
            LedgerId,
            LedgerTransactionKind.Expense,
            Guid.NewGuid(),
            new DateOnly(2025, 3, 21),
            25m,
            "IRR",
            1,
            2,
            "coffee");

        var composer = new LedgerFullExportComposer(
            new FakeLedgerRepository(ledger),
            new FakeAccountRepository(account),
            new FakeCategoryRepository(category),
            new FakeTagRepository(tag),
            new FakeTransactionRepository(transaction),
            new FakeClassificationRepository());

        var payload = await composer.ComposeAsync(LedgerId, CancellationToken.None);
        var json = JsonSerializer.Serialize(payload);
        var roundTrip = JsonSerializer.Deserialize<JsonElement>(json);

        Assert.Equal(LedgerFullExportComposer.CurrentFormatVersion, roundTrip.GetProperty("FormatVersion").GetInt32());
        Assert.Equal(1, roundTrip.GetProperty("Accounts").GetArrayLength());
        Assert.Equal(1, roundTrip.GetProperty("Transactions").GetArrayLength());
        Assert.Equal("Personal", roundTrip.GetProperty("Ledger").GetProperty("Name").GetString());
    }

    private sealed class FakeLedgerRepository(LedgerEntity ledger) : ILedgerRepository
    {
        public Task<bool> ExistsAsync(Guid ledgerId, CancellationToken cancellationToken = default) => Task.FromResult(ledgerId == ledger.Id);
        public Task<LedgerEntity?> GetByIdAsync(Guid ledgerId, CancellationToken cancellationToken = default) =>
            Task.FromResult(ledgerId == ledger.Id ? ledger : null);
        public Task<IReadOnlyList<LedgerEntity>> ListByIdsAsync(IReadOnlyCollection<Guid> ledgerIds, CancellationToken cancellationToken = default) =>
            Task.FromResult<IReadOnlyList<LedgerEntity>>([ledger]);
        public Task AddAsync(LedgerEntity ledgerToAdd, CancellationToken cancellationToken = default) => Task.CompletedTask;
        public Task<LedgerEntity?> GetByIdForUpdateAsync(Guid ledgerId, CancellationToken cancellationToken = default) => GetByIdAsync(ledgerId, cancellationToken);
    }

    private sealed class FakeAccountRepository(Account account) : Domain.Models.Core.Aggregate.Accounts.Repository.IAccountRepository
    {
        public Task<Account?> GetByIdAsync(Guid ledgerId, ulong accountId, CancellationToken cancellationToken = default) => Task.FromResult<Account?>(account);
        public Task<IReadOnlyList<Account>> ListForLedgerAsync(Guid ledgerId, CancellationToken cancellationToken = default) => Task.FromResult<IReadOnlyList<Account>>([account]);
        public Task AddAsync(Account accountToAdd, CancellationToken cancellationToken = default) => Task.CompletedTask;
        public Task<Account?> GetByIdForUpdateAsync(Guid ledgerId, ulong accountId, CancellationToken cancellationToken = default) => GetByIdAsync(ledgerId, accountId, cancellationToken);
        public Task<Account?> GetByCodeAsync(Guid ledgerId, string code, CancellationToken cancellationToken = default) => Task.FromResult<Account?>(null);
    }

    private sealed class FakeCategoryRepository(TransactionCategory category) : Domain.Models.Core.Aggregate.Categories.Repository.ITransactionCategoryRepository
    {
        public Task AddAsync(TransactionCategory categoryToAdd, CancellationToken cancellationToken = default) => Task.CompletedTask;
        public Task<TransactionCategory?> GetByIdAsync(Guid ledgerId, Guid categoryId, CancellationToken cancellationToken = default) => Task.FromResult<TransactionCategory?>(category);
        public Task<TransactionCategory?> GetByIdForUpdateAsync(Guid ledgerId, Guid categoryId, CancellationToken cancellationToken = default) => GetByIdAsync(ledgerId, categoryId, cancellationToken);
        public Task<IReadOnlyList<TransactionCategory>> ListForLedgerAsync(Guid ledgerId, CancellationToken cancellationToken = default) => Task.FromResult<IReadOnlyList<TransactionCategory>>([category]);
    }

    private sealed class FakeTagRepository(TransactionTag tag) : Domain.Models.Core.Aggregate.Tags.Repository.ITransactionTagRepository
    {
        public Task AddAsync(TransactionTag tagToAdd, CancellationToken cancellationToken = default) => Task.CompletedTask;
        public Task<TransactionTag?> GetByIdAsync(Guid ledgerId, Guid tagId, CancellationToken cancellationToken = default) => Task.FromResult<TransactionTag?>(tag);
        public Task<IReadOnlyList<TransactionTag>> ListForLedgerAsync(Guid ledgerId, CancellationToken cancellationToken = default) => Task.FromResult<IReadOnlyList<TransactionTag>>([tag]);
        public Task<TransactionTag?> GetByNameAsync(Guid ledgerId, string name, CancellationToken cancellationToken = default) => Task.FromResult<TransactionTag?>(tag);
        public Task<TransactionTag?> GetByIdForUpdateAsync(Guid ledgerId, Guid tagId, CancellationToken cancellationToken = default) => GetByIdAsync(ledgerId, tagId, cancellationToken);
    }

    private sealed class FakeTransactionRepository(LedgerTransaction transaction) : ILedgerTransactionRepository
    {
        public Task AddAsync(LedgerTransaction transactionToAdd, CancellationToken cancellationToken = default) => Task.CompletedTask;
        public Task<LedgerTransaction?> GetByIdAsync(Guid ledgerId, Guid transactionId, CancellationToken cancellationToken = default) => Task.FromResult<LedgerTransaction?>(transaction);
        public Task<LedgerTransaction?> GetByIdForUpdateAsync(Guid ledgerId, Guid transactionId, CancellationToken cancellationToken = default) => GetByIdAsync(ledgerId, transactionId, cancellationToken);
        public Task<IReadOnlyList<LedgerTransaction>> ListForLedgerAsync(Guid ledgerId, CancellationToken cancellationToken = default) => Task.FromResult<IReadOnlyList<LedgerTransaction>>([transaction]);

        public Task<IReadOnlyList<LedgerTransaction>> ListForPrimaryAccountThroughAsync(Guid ledgerId, ulong primaryAccountId, DateOnly throughDate, CancellationToken cancellationToken = default) =>
            Task.FromResult<IReadOnlyList<LedgerTransaction>>([transaction]);
    }

    private sealed class FakeClassificationRepository : ILedgerTransactionClassificationRepository
    {
        public Task ReplaceSplitsAsync(Guid ledgerId, Guid ledgerTransactionId, IReadOnlyList<LedgerTransactionCategorySplit> splits, CancellationToken cancellationToken = default) => Task.CompletedTask;
        public Task ReplaceTagsAsync(Guid ledgerId, Guid ledgerTransactionId, IReadOnlyList<LedgerTransactionTagLink> links, CancellationToken cancellationToken = default) => Task.CompletedTask;
        public Task<IReadOnlyList<LedgerTransactionCategorySplit>> GetSplitsAsync(Guid ledgerId, Guid ledgerTransactionId, CancellationToken cancellationToken = default) => Task.FromResult<IReadOnlyList<LedgerTransactionCategorySplit>>([]);
        public Task<IReadOnlyList<Guid>> GetTagIdsAsync(Guid ledgerId, Guid ledgerTransactionId, CancellationToken cancellationToken = default) => Task.FromResult<IReadOnlyList<Guid>>([]);
    }
}