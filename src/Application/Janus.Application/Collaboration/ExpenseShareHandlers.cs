using Common.Application.Authorization.Abstraction;
using Common.Application.Authorization.Contracts;
using Common.Application.Cqrs.Abstractions.Commands.Handler;
using Common.Application.Cqrs.Abstractions.Queries.Handler;
using Common.Domain.Exceptions.Adapters;
using Janus.Application.Contracts.Collaboration;
using Janus.Application.Contracts.Persistence;
using Janus.Domain.Models.Core.Aggregate.Counterparties.Repository;
using Janus.Domain.Models.Core.Aggregate.ExpenseShares;
using Janus.Domain.Models.Core.Aggregate.ExpenseShares.Entities;
using Janus.Domain.Models.Core.Aggregate.ExpenseShares.Repository;
using Janus.Domain.Models.Core.Aggregate.Ledgers.Repository;
using Janus.Domain.Models.Core.Collaboration;
using Janus.Domain.Models.Core.Services;
using Janus.Domain.Models.Core.ValueObjects;

namespace Janus.Application.Collaboration;

internal sealed class CreateLedgerExpenseShareAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<CreateLedgerExpenseShareCommand>
{
    public Task<AuthorizationResult> AuthorizeAsync(CreateLedgerExpenseShareCommand request, CancellationToken cancellationToken) =>
        CollaborationAuthorization.RequirePermissionAsync(
            currentUser, members, request.LedgerId, LedgerPermission.ManageExpenseShares, cancellationToken);
}

internal sealed class CreateLedgerExpenseShareCommandHandler(
    ILedgerCounterpartyRepository counterparties,
    ILedgerExpenseShareRepository shares,
    IJanusUnitOfWork unitOfWork) : ICommandHandler<CreateLedgerExpenseShareCommand, LedgerExpenseShareDto>
{
    public async Task<LedgerExpenseShareDto> HandleAsync(CreateLedgerExpenseShareCommand request, CancellationToken cancellationToken)
    {
        var total = Money.Create(request.TotalAmount, request.CurrencyCode);
        var weights = request.Participants
            .Select(p => new ExpenseShareAllocationCalculator.ShareWeight(p.CounterpartyId, p.ShareNumerator, p.ShareDenominator))
            .ToList();

        var allocations = ExpenseShareAllocationCalculator.Allocate(total, weights);
        var shareId = Guid.CreateVersion7();

        foreach (var id in allocations.Select(a => a.CounterpartyId).Distinct())
        {
            if (await counterparties.GetByIdAsync(request.LedgerId, id, cancellationToken).ConfigureAwait(false) is null)
                throw new NotFoundException("LedgerCounterparty", id);
        }

        var inputWeight = request.Participants.ToDictionary(p => p.CounterpartyId);
        var participants = allocations.Select(a =>
        {
            var w = inputWeight[a.CounterpartyId];
            return ExpenseShareParticipant.Create(
                Guid.CreateVersion7(),
                shareId,
                a.CounterpartyId,
                w.ShareNumerator,
                w.ShareDenominator,
                a.Owed);
        }).ToList();

        var row = LedgerExpenseShare.Create(
            shareId,
            request.LedgerId,
            request.Title,
            total,
            request.PaidByCounterpartyId,
            request.ExpenseOn,
            participants);

        await shares.AddAsync(row, cancellationToken).ConfigureAwait(false);
        await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return row.ToDto();
    }
}

internal sealed class MarkLedgerExpenseShareSettledAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<MarkLedgerExpenseShareSettledCommand>
{
    public Task<AuthorizationResult> AuthorizeAsync(MarkLedgerExpenseShareSettledCommand request, CancellationToken cancellationToken) =>
        CollaborationAuthorization.RequirePermissionAsync(
            currentUser, members, request.LedgerId, LedgerPermission.ManageExpenseShares, cancellationToken);
}

internal sealed class MarkLedgerExpenseShareSettledCommandHandler(
    ILedgerExpenseShareRepository shares,
    IJanusUnitOfWork unitOfWork) : ICommandHandler<MarkLedgerExpenseShareSettledCommand, LedgerExpenseShareDto>
{
    public async Task<LedgerExpenseShareDto> HandleAsync(MarkLedgerExpenseShareSettledCommand request, CancellationToken cancellationToken)
    {
        var row = await shares.GetByIdForUpdateAsync(request.LedgerId, request.ExpenseShareId, cancellationToken)
            .ConfigureAwait(false)
            ?? throw new NotFoundException("LedgerExpenseShare", request.ExpenseShareId);

        row.MarkSettled();
        await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return row.ToDto();
    }
}

internal sealed class RecordLedgerExpenseSettlementAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<RecordLedgerExpenseSettlementCommand>
{
    public Task<AuthorizationResult> AuthorizeAsync(RecordLedgerExpenseSettlementCommand request, CancellationToken cancellationToken) =>
        CollaborationAuthorization.RequirePermissionAsync(
            currentUser, members, request.LedgerId, LedgerPermission.ManageExpenseShares, cancellationToken);
}

internal sealed class RecordLedgerExpenseSettlementCommandHandler(
    ILedgerCounterpartyRepository counterparties,
    ILedgerExpenseSettlementRepository settlements,
    IJanusUnitOfWork unitOfWork) : ICommandHandler<RecordLedgerExpenseSettlementCommand, LedgerExpenseSettlementDto>
{
    public async Task<LedgerExpenseSettlementDto> HandleAsync(RecordLedgerExpenseSettlementCommand request, CancellationToken cancellationToken)
    {
        foreach (var id in new[] { request.FromCounterpartyId, request.ToCounterpartyId })
        {
            if (await counterparties.GetByIdAsync(request.LedgerId, id, cancellationToken).ConfigureAwait(false) is null)
                throw new NotFoundException("LedgerCounterparty", id);
        }

        var row = LedgerExpenseSettlement.Record(
            Guid.CreateVersion7(),
            request.LedgerId,
            request.FromCounterpartyId,
            request.ToCounterpartyId,
            Money.Create(request.Amount, request.CurrencyCode),
            request.SettledOn,
            request.Memo);

        await settlements.AddAsync(row, cancellationToken).ConfigureAwait(false);
        await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return row.ToDto();
    }
}

internal sealed class ListLedgerExpenseSharesAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<ListLedgerExpenseSharesQuery>
{
    public Task<AuthorizationResult> AuthorizeAsync(ListLedgerExpenseSharesQuery request, CancellationToken cancellationToken) =>
        CollaborationAuthorization.RequirePermissionAsync(
            currentUser, members, request.LedgerId, LedgerPermission.ViewExpenseShares, cancellationToken);
}

internal sealed class ListLedgerExpenseSharesQueryHandler(ILedgerExpenseShareRepository shares)
    : IQueryHandler<ListLedgerExpenseSharesQuery, IReadOnlyList<LedgerExpenseShareDto>>
{
    public async Task<IReadOnlyList<LedgerExpenseShareDto>> HandleAsync(
        ListLedgerExpenseSharesQuery request,
        CancellationToken cancellationToken)
    {
        var rows = await shares.ListByLedgerAsync(request.LedgerId, request.IncludeSettled, cancellationToken).ConfigureAwait(false);
        return rows.Select(r => r.ToDto()).ToList();
    }
}

internal sealed class GetLedgerExpenseShareAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<GetLedgerExpenseShareQuery>
{
    public Task<AuthorizationResult> AuthorizeAsync(GetLedgerExpenseShareQuery request, CancellationToken cancellationToken) =>
        CollaborationAuthorization.RequirePermissionAsync(
            currentUser, members, request.LedgerId, LedgerPermission.ViewExpenseShares, cancellationToken);
}

internal sealed class GetLedgerExpenseShareQueryHandler(ILedgerExpenseShareRepository shares)
    : IQueryHandler<GetLedgerExpenseShareQuery, LedgerExpenseShareDto>
{
    public async Task<LedgerExpenseShareDto> HandleAsync(GetLedgerExpenseShareQuery request, CancellationToken cancellationToken)
    {
        var row = await shares.GetByIdAsync(request.LedgerId, request.ExpenseShareId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("LedgerExpenseShare", request.ExpenseShareId);
        return row.ToDto();
    }
}

internal sealed class GetExpenseShareSettleUpPlanAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<GetExpenseShareSettleUpPlanQuery>
{
    public Task<AuthorizationResult> AuthorizeAsync(GetExpenseShareSettleUpPlanQuery request, CancellationToken cancellationToken) =>
        CollaborationAuthorization.RequirePermissionAsync(
            currentUser, members, request.LedgerId, LedgerPermission.ViewExpenseShares, cancellationToken);
}

internal sealed class GetExpenseShareSettleUpPlanQueryHandler(ILedgerExpenseShareRepository shares)
    : IQueryHandler<GetExpenseShareSettleUpPlanQuery, IReadOnlyList<SettleUpTransferDto>>
{
    public async Task<IReadOnlyList<SettleUpTransferDto>> HandleAsync(
        GetExpenseShareSettleUpPlanQuery request,
        CancellationToken cancellationToken)
    {
        var open = await shares.ListUnsettledByLedgerAsync(request.LedgerId, cancellationToken).ConfigureAwait(false);
        var nets = ExpenseShareNetBalanceCalculator.Compute(open, request.CurrencyCode);
        var plan = MinimalTransferSettleUpCalculator.Compute(nets);
        return plan.Select(t => new SettleUpTransferDto(
            t.FromCounterpartyId,
            t.ToCounterpartyId,
            t.Amount,
            request.CurrencyCode)).ToList();
    }
}

internal sealed class ListLedgerExpenseSettlementsAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<ListLedgerExpenseSettlementsQuery>
{
    public Task<AuthorizationResult> AuthorizeAsync(ListLedgerExpenseSettlementsQuery request, CancellationToken cancellationToken) =>
        CollaborationAuthorization.RequirePermissionAsync(
            currentUser, members, request.LedgerId, LedgerPermission.ViewExpenseShares, cancellationToken);
}

internal sealed class ListLedgerExpenseSettlementsQueryHandler(ILedgerExpenseSettlementRepository settlements)
    : IQueryHandler<ListLedgerExpenseSettlementsQuery, IReadOnlyList<LedgerExpenseSettlementDto>>
{
    public async Task<IReadOnlyList<LedgerExpenseSettlementDto>> HandleAsync(
        ListLedgerExpenseSettlementsQuery request,
        CancellationToken cancellationToken)
    {
        var rows = await settlements.ListByLedgerAsync(request.LedgerId, cancellationToken).ConfigureAwait(false);
        return rows.Select(r => r.ToDto()).ToList();
    }
}