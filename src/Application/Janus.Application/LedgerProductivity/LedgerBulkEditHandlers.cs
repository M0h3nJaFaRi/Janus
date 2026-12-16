using Common.Application.Authorization.Abstraction;
using Common.Application.Authorization.Contracts;
using Common.Application.Cqrs.Abstractions.Commands.Handler;
using Common.Application.Cqrs.Abstractions.Queries.Handler;
using Common.Domain.Exceptions.Adapters;
using Janus.Application.Contracts.Ledger.BulkEdit;
using Janus.Application.Contracts.Ledger.Search;
using Janus.Application.Contracts.Persistence;
using Janus.Application.LedgerTransactions;
using Janus.Application.LedgerTransactions.Ports;
using Janus.Application.Ledgers;
using Janus.Domain.Models.Core.Aggregate.BulkEdits;
using Janus.Domain.Models.Core.Aggregate.BulkEdits.Entities;
using Janus.Domain.Models.Core.Aggregate.BulkEdits.Enums;
using Janus.Domain.Models.Core.Aggregate.BulkEdits.Repository;
using Janus.Domain.Models.Core.Aggregate.Categories.Repository;
using Janus.Domain.Models.Core.Aggregate.LedgerTransactions.Repository;
using Janus.Domain.Models.Core.Aggregate.Ledgers.Enums;
using Janus.Domain.Models.Core.Aggregate.Ledgers.Repository;
using Janus.Domain.Models.Core.Aggregate.Tags.Repository;

namespace Janus.Application.LedgerProductivity;

internal sealed class ApplyBulkEditByIdsAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<ApplyBulkEditByIdsCommand>
{
    public Task<AuthorizationResult> AuthorizeAsync(ApplyBulkEditByIdsCommand request, CancellationToken cancellationToken) =>
        LedgerMembership.RequireRoleAsync(
            currentUser, members, request.LedgerId, cancellationToken, LedgerMemberRole.Owner, LedgerMemberRole.Editor);
}

internal static class LedgerBulkEditApplier
{
    public static async Task<LedgerBulkEditSession> ApplyToTransactionIdsAsync(
        Guid ledgerId,
        Guid idempotencyId,
        IReadOnlyList<Guid> transactionIds,
        BulkEditPatchDto patch,
        ILedgerBulkEditSessionRepository sessions,
        ILedgerTransactionRepository transactions,
        ITransactionCategoryRepository categories,
        ITransactionTagRepository tags,
        MonthLockPostingGuard monthLock,
        IJanusUnitOfWork unitOfWork,
        CancellationToken cancellationToken)
    {
        var existing = await sessions.GetByIdempotencyAsync(ledgerId, idempotencyId, cancellationToken)
            .ConfigureAwait(false);
        if (existing is not null)
            return existing;

        if (!patch.ChangeMemo && !patch.ChangeClassification)
            throw new Common.Application.Exceptions.Adapters.ValidationException(
                new Dictionary<string, string[]> { ["Patch"] = ["At least one of ChangeMemo or ChangeClassification must be true."] });

        if (transactionIds.Count == 0)
            throw new Common.Application.Exceptions.Adapters.ValidationException(
                new Dictionary<string, string[]> { ["TransactionIds"] = ["TransactionIds must not be empty."] });

        var changes = new List<LedgerBulkEditChange>();
        var sessionId = Guid.CreateVersion7();

        foreach (var txnId in transactionIds.Distinct())
        {
            var txn = await transactions.GetByIdForUpdateAsync(ledgerId, txnId, cancellationToken).ConfigureAwait(false)
                ?? throw new NotFoundException("LedgerTransaction", txnId);

            var snapshot = BulkEditTransactionSnapshot.Capture(txn);
            changes.Add(LedgerBulkEditChange.Create(
                Guid.CreateVersion7(),
                ledgerId,
                sessionId,
                txnId,
                snapshot.ToJson()));

            await LedgerBulkEditExecutor.CaptureAndApplyAsync(
                txn,
                patch,
                monthLock,
                ledgerId,
                categories,
                tags,
                cancellationToken).ConfigureAwait(false);
        }

        var session = LedgerBulkEditSession.CreateApplied(sessionId, ledgerId, idempotencyId.ToString("D"), changes);
        await sessions.AddAsync(session, cancellationToken).ConfigureAwait(false);
        await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return session;
    }
}

internal sealed class ApplyBulkEditByIdsCommandHandler(
    ILedgerBulkEditSessionRepository sessions,
    ILedgerTransactionRepository transactions,
    ITransactionCategoryRepository categories,
    ITransactionTagRepository tags,
    MonthLockPostingGuard monthLock,
    IJanusUnitOfWork unitOfWork) : ICommandHandler<ApplyBulkEditByIdsCommand, LedgerBulkEditSessionDto>
{
    public async Task<LedgerBulkEditSessionDto> HandleAsync(ApplyBulkEditByIdsCommand request, CancellationToken cancellationToken)
    {
        var session = await LedgerBulkEditApplier.ApplyToTransactionIdsAsync(
            request.LedgerId,
            request.IdempotencyId,
            request.TransactionIds,
            request.Patch,
            sessions,
            transactions,
            categories,
            tags,
            monthLock,
            unitOfWork,
            cancellationToken).ConfigureAwait(false);
        return LedgerProductivityMapper.ToDto(session);
    }
}

internal sealed class ApplyBulkEditBySearchAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<ApplyBulkEditBySearchCommand>
{
    public Task<AuthorizationResult> AuthorizeAsync(ApplyBulkEditBySearchCommand request, CancellationToken cancellationToken) =>
        LedgerMembership.RequireRoleAsync(
            currentUser, members, request.LedgerId, cancellationToken, LedgerMemberRole.Owner, LedgerMemberRole.Editor);
}

internal sealed class ApplyBulkEditBySearchCommandHandler(
    ILedgerTransactionSearchReadModel search,
    ILedgerBulkEditSessionRepository sessions,
    ILedgerTransactionRepository transactions,
    ITransactionCategoryRepository categories,
    ITransactionTagRepository tags,
    MonthLockPostingGuard monthLock,
    IJanusUnitOfWork unitOfWork) : ICommandHandler<ApplyBulkEditBySearchCommand, LedgerBulkEditSessionDto>
{
    public async Task<LedgerBulkEditSessionDto> HandleAsync(ApplyBulkEditBySearchCommand request, CancellationToken cancellationToken)
    {
        var spec = LedgerProductivityMapper.ToDomain(request.SearchSpec);
        spec.Validate();

        var matches = await search.SearchAsync(request.LedgerId, spec, 0, request.MaxTransactions, cancellationToken)
            .ConfigureAwait(false);
        var ids = matches.Select(m => m.Id).ToList();

        var session = await LedgerBulkEditApplier.ApplyToTransactionIdsAsync(
            request.LedgerId,
            request.IdempotencyId,
            ids,
            request.Patch,
            sessions,
            transactions,
            categories,
            tags,
            monthLock,
            unitOfWork,
            cancellationToken).ConfigureAwait(false);
        return LedgerProductivityMapper.ToDto(session);
    }
}

internal sealed class UndoLedgerBulkEditAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<UndoLedgerBulkEditCommand>
{
    public Task<AuthorizationResult> AuthorizeAsync(UndoLedgerBulkEditCommand request, CancellationToken cancellationToken) =>
        LedgerMembership.RequireRoleAsync(
            currentUser, members, request.LedgerId, cancellationToken, LedgerMemberRole.Owner, LedgerMemberRole.Editor);
}

internal sealed class UndoLedgerBulkEditCommandHandler(
    ILedgerBulkEditSessionRepository sessions,
    ILedgerTransactionRepository transactions,
    MonthLockPostingGuard monthLock,
    IJanusUnitOfWork unitOfWork) : ICommandHandler<UndoLedgerBulkEditCommand, LedgerBulkEditSessionDto>
{
    public async Task<LedgerBulkEditSessionDto> HandleAsync(UndoLedgerBulkEditCommand request, CancellationToken cancellationToken)
    {
        var session = await sessions.GetByIdForUpdateAsync(request.LedgerId, request.SessionId, cancellationToken)
            .ConfigureAwait(false)
            ?? throw new NotFoundException("LedgerBulkEditSession", request.SessionId);

        if (session.Status == LedgerBulkEditSessionStatus.Undone)
            return LedgerProductivityMapper.ToDto(session);

        foreach (var change in session.Changes)
        {
            var txn = await transactions.GetByIdForUpdateAsync(request.LedgerId, change.LedgerTransactionId, cancellationToken)
                .ConfigureAwait(false)
                ?? throw new NotFoundException("LedgerTransaction", change.LedgerTransactionId);

            var snapshot = BulkEditTransactionSnapshot.FromJson(change.BeforeStateJson);
            await LedgerBulkEditExecutor.RestoreSnapshotAsync(txn, snapshot, monthLock, request.LedgerId, cancellationToken)
                .ConfigureAwait(false);
        }

        session.MarkUndone();
        await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return LedgerProductivityMapper.ToDto(session);
    }
}

internal sealed class GetLedgerBulkEditSessionAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<GetLedgerBulkEditSessionQuery>
{
    public Task<AuthorizationResult> AuthorizeAsync(GetLedgerBulkEditSessionQuery request, CancellationToken cancellationToken) =>
        LedgerMembership.RequireRoleAsync(
            currentUser,
            members,
            request.LedgerId,
            cancellationToken,
            LedgerMemberRole.Owner,
            LedgerMemberRole.Editor,
            LedgerMemberRole.Viewer);
}

internal sealed class GetLedgerBulkEditSessionQueryHandler(ILedgerBulkEditSessionRepository sessions)
    : IQueryHandler<GetLedgerBulkEditSessionQuery, LedgerBulkEditSessionDto>
{
    public async Task<LedgerBulkEditSessionDto> HandleAsync(GetLedgerBulkEditSessionQuery request, CancellationToken cancellationToken)
    {
        var session = await sessions.GetByIdForUpdateAsync(request.LedgerId, request.SessionId, cancellationToken)
            .ConfigureAwait(false)
            ?? throw new NotFoundException("LedgerBulkEditSession", request.SessionId);
        return LedgerProductivityMapper.ToDto(session);
    }
}