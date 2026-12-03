using Common.Application.Authorization.Abstraction;
using Common.Application.Authorization.Contracts;
using Common.Application.Cqrs.Abstractions.Commands.Handler;
using Common.Application.Cqrs.Abstractions.Queries.Handler;
using Common.Domain.Exceptions.Adapters;
using Janus.Application.Contracts.Budgeting.MonthLock;
using Janus.Application.Contracts.Persistence;
using Janus.Application.LedgerCredit;
using Janus.Application.Ledgers;
using Janus.Domain.Models.Core.Aggregate.BudgetMonthLocks;
using Janus.Domain.Models.Core.Aggregate.BudgetMonthLocks.Repository;
using Janus.Domain.Models.Core.Aggregate.BudgetPeriods.Repository;
using Janus.Domain.Models.Core.Aggregate.Ledgers.Enums;
using Janus.Domain.Models.Core.Aggregate.Ledgers.Repository;

namespace Janus.Application.Budgeting;

internal sealed class GetBudgetMonthLockAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<GetBudgetMonthLockQuery>
{
    public Task<AuthorizationResult> AuthorizeAsync(GetBudgetMonthLockQuery request, CancellationToken cancellationToken) =>
        LedgerMembership.RequireRoleAsync(
            currentUser, members, request.LedgerId, cancellationToken,
            LedgerMemberRole.Owner, LedgerMemberRole.Editor, LedgerMemberRole.Viewer);
}

internal sealed class GetBudgetMonthLockQueryHandler(
    IBudgetPeriodRepository periods,
    IBudgetMonthLockRepository monthLocks) : IQueryHandler<GetBudgetMonthLockQuery, BudgetMonthLockDto?>
{
    public async Task<BudgetMonthLockDto?> HandleAsync(GetBudgetMonthLockQuery request, CancellationToken cancellationToken)
    {
        _ = await periods.GetByIdAsync(request.LedgerId, request.PeriodId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("BudgetPeriod", request.PeriodId);

        var row = await monthLocks.GetByPeriodIdAsync(request.LedgerId, request.PeriodId, cancellationToken).ConfigureAwait(false);
        return row?.ToDto();
    }
}

internal sealed class LockBudgetMonthAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<LockBudgetMonthCommand>
{
    public Task<AuthorizationResult> AuthorizeAsync(LockBudgetMonthCommand request, CancellationToken cancellationToken) =>
        LedgerMembership.RequireRoleAsync(currentUser, members, request.LedgerId, cancellationToken, LedgerMemberRole.Owner, LedgerMemberRole.Editor);
}

internal sealed class LockBudgetMonthCommandHandler(
    IBudgetPeriodRepository periods,
    IBudgetMonthLockRepository monthLocks,
    IJanusUnitOfWork unitOfWork) : ICommandHandler<LockBudgetMonthCommand, BudgetMonthLockDto>
{
    public async Task<BudgetMonthLockDto> HandleAsync(LockBudgetMonthCommand request, CancellationToken cancellationToken)
    {
        _ = await periods.GetByIdAsync(request.LedgerId, request.PeriodId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("BudgetPeriod", request.PeriodId);

        var row = await monthLocks.GetForUpdateByPeriodIdAsync(request.LedgerId, request.PeriodId, cancellationToken).ConfigureAwait(false);
        if (row is null)
        {
            row = BudgetMonthLock.CreateOpen(Guid.CreateVersion7(), request.LedgerId, request.PeriodId);
            await monthLocks.AddAsync(row, cancellationToken).ConfigureAwait(false);
        }

        row.Lock();
        await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return row.ToDto();
    }
}

internal sealed class UnlockBudgetMonthAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<UnlockBudgetMonthCommand>
{
    public Task<AuthorizationResult> AuthorizeAsync(UnlockBudgetMonthCommand request, CancellationToken cancellationToken) =>
        LedgerMembership.RequireRoleAsync(currentUser, members, request.LedgerId, cancellationToken, LedgerMemberRole.Owner);
}

internal sealed class UnlockBudgetMonthCommandHandler(
    IBudgetPeriodRepository periods,
    IBudgetMonthLockRepository monthLocks,
    IJanusUnitOfWork unitOfWork) : ICommandHandler<UnlockBudgetMonthCommand, BudgetMonthLockDto>
{
    public async Task<BudgetMonthLockDto> HandleAsync(UnlockBudgetMonthCommand request, CancellationToken cancellationToken)
    {
        _ = await periods.GetByIdAsync(request.LedgerId, request.PeriodId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("BudgetPeriod", request.PeriodId);

        var row = await monthLocks.GetForUpdateByPeriodIdAsync(request.LedgerId, request.PeriodId, cancellationToken).ConfigureAwait(false)
            ?? throw new InvalidOperationException("Budget period has no lock record; lock the period before unlocking.");

        var at = DateTimeOffset.UtcNow;
        row.Unlock(request.Reason);
        var audit = BudgetMonthUnlockAudit.Create(
            Guid.CreateVersion7(),
            request.LedgerId,
            row.Id,
            request.PeriodId,
            request.Reason,
            at);
        await monthLocks.AddUnlockAuditAsync(audit, cancellationToken).ConfigureAwait(false);
        await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return row.ToDto();
    }
}

internal sealed class ListBudgetMonthUnlockAuditsAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<ListBudgetMonthUnlockAuditsQuery>
{
    public Task<AuthorizationResult> AuthorizeAsync(ListBudgetMonthUnlockAuditsQuery request, CancellationToken cancellationToken) =>
        LedgerMembership.RequireRoleAsync(
            currentUser, members, request.LedgerId, cancellationToken,
            LedgerMemberRole.Owner, LedgerMemberRole.Editor, LedgerMemberRole.Viewer);
}

internal sealed class ListBudgetMonthUnlockAuditsQueryHandler(
    IBudgetPeriodRepository periods,
    IBudgetMonthLockRepository monthLocks) : IQueryHandler<ListBudgetMonthUnlockAuditsQuery, IReadOnlyList<BudgetMonthUnlockAuditDto>>
{
    public async Task<IReadOnlyList<BudgetMonthUnlockAuditDto>> HandleAsync(
        ListBudgetMonthUnlockAuditsQuery request,
        CancellationToken cancellationToken)
    {
        _ = await periods.GetByIdAsync(request.LedgerId, request.PeriodId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("BudgetPeriod", request.PeriodId);

        var list = await monthLocks.ListUnlockAuditsAsync(request.LedgerId, request.PeriodId, cancellationToken).ConfigureAwait(false);
        return list.Select(a => a.ToDto()).ToArray();
    }
}