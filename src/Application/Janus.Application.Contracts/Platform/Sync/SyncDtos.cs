namespace Janus.Application.Contracts.Platform.Sync;

public sealed record SyncChangeFeedEntryDto(
    ulong Seq,
    Guid ChangeId,
    string EntityType,
    Guid EntityId,
    string Operation,
    DateTimeOffset OccurredAt,
    bool IsTombstone);

public sealed record SyncChangeFeedPageDto(
    IReadOnlyList<SyncChangeFeedEntryDto> Entries,
    ulong LatestSeq,
    bool HasMore);

public sealed record SyncCursorDto(ulong LatestSeq);

public sealed record SyncLedgerTransactionSnapshotDto(
    Guid Id,
    Guid LedgerId,
    string? Memo,
    uint RowVersion,
    ulong? LastChangeSeq);

public sealed record SyncPushLedgerTransactionMemoResultDto(
    bool Accepted,
    SyncLedgerTransactionSnapshotDto? Snapshot,
    ulong LatestChangeSeq);