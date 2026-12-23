using Common.Application.Authorization.Abstraction;
using Common.Application.Authorization.Contracts;
using Common.Application.Cqrs.Abstractions.Commands.Handler;
using Common.Application.Cqrs.Abstractions.Queries.Handler;
using Common.Domain.Exceptions.Adapters;
using Janus.Application.Contracts.Platform.Sync;
using Janus.Application.Contracts.Persistence;
using Janus.Application.Ledgers;
using Janus.Domain.Models.Core.Aggregate.Ledgers.Enums;
using Janus.Domain.Models.Core.Aggregate.Ledgers.Repository;
using Janus.Domain.Models.Core.Aggregate.LedgerTransactions.Repository;
using Janus.Domain.Models.Core.Aggregate.PlatformLogging.Repository;

namespace Janus.Application.Platform;

internal sealed class GetSyncChangeFeedAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<GetSyncChangeFeedQuery>
{
    public Task<AuthorizationResult> AuthorizeAsync(GetSyncChangeFeedQuery request, CancellationToken cancellationToken) =>
        LedgerMembership.RequireRoleAsync(
            currentUser, members, request.LedgerId, cancellationToken,
            LedgerMemberRole.Owner, LedgerMemberRole.Editor, LedgerMemberRole.Viewer);
}

internal sealed class GetSyncChangeFeedQueryHandler(IChangeLogRepository changeLog)
    : IQueryHandler<GetSyncChangeFeedQuery, SyncChangeFeedPageDto>
{
    public async Task<SyncChangeFeedPageDto> HandleAsync(GetSyncChangeFeedQuery request, CancellationToken cancellationToken)
    {
        var limit = Math.Clamp(request.Limit, 1, 500);
        var rows = await changeLog.ListAfterSeqAsync(request.LedgerId, request.AfterSeq, limit + 1, cancellationToken)
            .ConfigureAwait(false);
        var hasMore = rows.Count > limit;
        var page = hasMore ? rows.Take(limit).ToList() : rows;
        var latest = await changeLog.GetLatestSeqAsync(request.LedgerId, cancellationToken).ConfigureAwait(false);

        var entries = page.Select(r => new SyncChangeFeedEntryDto(
            r.Seq,
            r.ChangeId,
            r.EntityType,
            r.EntityId,
            r.Operation,
            r.OccurredAt,
            string.Equals(r.Operation, "delete", StringComparison.OrdinalIgnoreCase))).ToList();

        return new SyncChangeFeedPageDto(entries, latest, hasMore);
    }
}

internal sealed class GetSyncCursorAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<GetSyncCursorQuery>
{
    public Task<AuthorizationResult> AuthorizeAsync(GetSyncCursorQuery request, CancellationToken cancellationToken) =>
        LedgerMembership.RequireRoleAsync(
            currentUser, members, request.LedgerId, cancellationToken,
            LedgerMemberRole.Owner, LedgerMemberRole.Editor, LedgerMemberRole.Viewer);
}

internal sealed class GetSyncCursorQueryHandler(IChangeLogRepository changeLog)
    : IQueryHandler<GetSyncCursorQuery, SyncCursorDto>
{
    public async Task<SyncCursorDto> HandleAsync(GetSyncCursorQuery request, CancellationToken cancellationToken)
    {
        var latest = await changeLog.GetLatestSeqAsync(request.LedgerId, cancellationToken).ConfigureAwait(false);
        return new SyncCursorDto(latest);
    }
}

internal sealed class SyncPushLedgerTransactionMemoAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<SyncPushLedgerTransactionMemoCommand>
{
    public async Task<AuthorizationResult> AuthorizeAsync(SyncPushLedgerTransactionMemoCommand request, CancellationToken cancellationToken)
    {
        var required = request.ForceMergeMetadata
            ? new[] { LedgerMemberRole.Owner, LedgerMemberRole.Editor }
            : new[] { LedgerMemberRole.Owner, LedgerMemberRole.Editor };

        return await LedgerMembership.RequireRoleAsync(currentUser, members, request.LedgerId, cancellationToken, required)
            .ConfigureAwait(false);
    }
}

internal sealed class SyncPushLedgerTransactionMemoCommandHandler(
    ILedgerTransactionRepository transactions,
    IChangeLogRepository changeLog,
    IJanusUnitOfWork unitOfWork) : ICommandHandler<SyncPushLedgerTransactionMemoCommand, SyncPushLedgerTransactionMemoResultDto>
{
    public async Task<SyncPushLedgerTransactionMemoResultDto> HandleAsync(
        SyncPushLedgerTransactionMemoCommand request,
        CancellationToken cancellationToken)
    {
        var txn = await transactions.GetByIdForUpdateAsync(request.LedgerId, request.TransactionId, cancellationToken)
            .ConfigureAwait(false)
            ?? throw new NotFoundException("LedgerTransaction", request.TransactionId);

        var latestSeq = await changeLog.GetLatestSeqAsync(request.LedgerId, cancellationToken).ConfigureAwait(false);

        if (txn.Version != request.ExpectedRowVersion)
        {
            if (!request.ForceMergeMetadata)
                return Conflict(txn, latestSeq);

            // ADR 0015: force_merge_metadata is editor-only and memo-only (already enforced by command shape).
        }

        txn.UpdateMemo(request.Memo);
        await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        latestSeq = await changeLog.GetLatestSeqAsync(request.LedgerId, cancellationToken).ConfigureAwait(false);
        return new SyncPushLedgerTransactionMemoResultDto(true, Success(txn, latestSeq), latestSeq);
    }

    private static SyncPushLedgerTransactionMemoResultDto Conflict(
        Domain.Models.Core.Aggregate.LedgerTransactions.LedgerTransaction txn,
        ulong latestSeq) =>
        new(false, Success(txn, latestSeq), latestSeq);

    private static SyncLedgerTransactionSnapshotDto Success(
        Domain.Models.Core.Aggregate.LedgerTransactions.LedgerTransaction txn,
        ulong latestSeq) =>
        new(txn.Id, txn.LedgerId, txn.Memo, txn.Version, latestSeq == 0 ? null : latestSeq);
}