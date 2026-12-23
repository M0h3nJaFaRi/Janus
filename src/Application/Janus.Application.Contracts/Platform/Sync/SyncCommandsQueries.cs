using Common.Application.Cqrs.Abstractions.Commands;
using Common.Application.Cqrs.Abstractions.Queries;

namespace Janus.Application.Contracts.Platform.Sync;

public sealed record GetSyncChangeFeedQuery(Guid LedgerId, ulong AfterSeq = 0, int Limit = 100)
    : IQuery<SyncChangeFeedPageDto>;

public sealed record GetSyncCursorQuery(Guid LedgerId) : IQuery<SyncCursorDto>;

public sealed record SyncPushLedgerTransactionMemoCommand(
    Guid LedgerId,
    Guid TransactionId,
    uint ExpectedRowVersion,
    string? Memo,
    bool ForceMergeMetadata,
    Guid IdempotencyId) : IIdempotentCommand<SyncPushLedgerTransactionMemoResultDto>;