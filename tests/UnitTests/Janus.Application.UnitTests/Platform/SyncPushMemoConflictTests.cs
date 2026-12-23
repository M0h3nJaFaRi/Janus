using Janus.Application.Contracts.Platform.Sync;
using Janus.Application.Platform;
using Janus.Application.Contracts.Persistence;
using Janus.Domain.Models.Core.Aggregate.LedgerTransactions;
using Janus.Domain.Models.Core.Aggregate.LedgerTransactions.Enums;
using Janus.Domain.Models.Core.Aggregate.LedgerTransactions.Repository;
using Janus.Domain.Models.Core.Aggregate.PlatformLogging.Entities;
using Janus.Domain.Models.Core.Aggregate.PlatformLogging.Repository;
using Xunit;

namespace Janus.Application.UnitTests.Platform;

public sealed class SyncPushMemoConflictTests
{
    [Fact]
    public async Task Push_rejects_when_row_version_stale()
    {
        var ledgerId = Guid.CreateVersion7();
        var txnId = Guid.CreateVersion7();
        var txn = LedgerTransaction.Create(
            txnId,
            ledgerId,
            LedgerTransactionKind.Expense,
            Guid.CreateVersion7(),
            new DateOnly(2026, 1, 1),
            100m,
            "IRR",
            1,
            2,
            "memo");

        var handler = new SyncPushLedgerTransactionMemoCommandHandler(
            new TxnRepo(txn),
            new ChangeLogFake(5),
            new UowFake());

        var result = await handler.HandleAsync(
            new SyncPushLedgerTransactionMemoCommand(ledgerId, txnId, 99, "new", false, Guid.CreateVersion7()),
            CancellationToken.None);

        Assert.False(result.Accepted);
        Assert.Equal("memo", result.Snapshot!.Memo);
        Assert.Equal(5ul, result.LatestChangeSeq);
    }

    private sealed class TxnRepo(LedgerTransaction txn) : ILedgerTransactionRepository
    {
        public Task<LedgerTransaction?> GetByIdForUpdateAsync(Guid ledgerId, Guid transactionId, CancellationToken cancellationToken = default) =>
            Task.FromResult<LedgerTransaction?>(txn);

        public Task AddAsync(LedgerTransaction transaction, CancellationToken cancellationToken = default) => Task.CompletedTask;

        public Task<LedgerTransaction?> GetByIdAsync(Guid ledgerId, Guid transactionId, CancellationToken cancellationToken = default) =>
            GetByIdForUpdateAsync(ledgerId, transactionId, cancellationToken);

        public Task<IReadOnlyList<LedgerTransaction>> ListForLedgerAsync(Guid ledgerId, CancellationToken cancellationToken = default) =>
            Task.FromResult<IReadOnlyList<LedgerTransaction>>([txn]);

        public Task<IReadOnlyList<LedgerTransaction>> ListForPrimaryAccountThroughAsync(Guid ledgerId, ulong primaryAccountId, DateOnly throughOn, CancellationToken cancellationToken = default) =>
            Task.FromResult<IReadOnlyList<LedgerTransaction>>([]);
    }

    private sealed class ChangeLogFake(ulong latest) : IChangeLogRepository
    {
        public Task<ulong> GetLatestSeqAsync(Guid ledgerId, CancellationToken cancellationToken = default) =>
            Task.FromResult(latest);

        public Task<IReadOnlyList<ChangeLog>> ListAfterSeqAsync(Guid ledgerId, ulong afterSeq, int take, CancellationToken cancellationToken = default) =>
            Task.FromResult<IReadOnlyList<ChangeLog>>([]);
    }

    private sealed class UowFake : IJanusUnitOfWork
    {
        public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) => Task.FromResult(1);
    }
}