using Common.Application.Authorization.Abstraction;
using Common.Application.Authorization.Contracts;
using Common.Application.Cqrs.Abstractions.Queries.Handler;
using Common.Domain.Exceptions.Adapters;
using Janus.Application.Contracts.Ledgers;
using Janus.Application.Contracts.Ledgers.GetLedger;
using Janus.Application.Contracts.Ledgers.ListLedgerMembers;
using Janus.Application.Contracts.Ledgers.ListLedgers;
using Janus.Domain.Models.Core.Aggregate.Ledgers.Repository;

namespace Janus.Application.Ledgers.Queries;

internal sealed class ListLedgersAuthorizationPolicy(ICurrentUserAccessor currentUser)
    : IAuthorizationPolicy<ListLedgersQuery>
{
    public Task<AuthorizationResult> AuthorizeAsync(ListLedgersQuery request, CancellationToken cancellationToken) =>
        LedgerMembership.RequireAuthenticatedAsync(currentUser, cancellationToken);
}

internal sealed class ListLedgersQueryHandler(
    ILedgerMemberRepository members,
    ILedgerRepository ledgers,
    ICurrentUserAccessor currentUser) : IQueryHandler<ListLedgersQuery, IReadOnlyList<LedgerDto>>
{
    public async Task<IReadOnlyList<LedgerDto>> HandleAsync(ListLedgersQuery request, CancellationToken cancellationToken)
    {
        var userId = currentUser.UserId!.Value;
        var ledgerIds = await members.ListLedgerIdsForUserAsync(userId, cancellationToken).ConfigureAwait(false);
        var rows = await ledgers.ListByIdsAsync(ledgerIds, cancellationToken).ConfigureAwait(false);
        return rows.Select(l => l.ToDto()).ToList();
    }
}

internal sealed class GetLedgerAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<GetLedgerQuery>
{
    public Task<AuthorizationResult> AuthorizeAsync(GetLedgerQuery request, CancellationToken cancellationToken) =>
        LedgerMembership.RequireMemberAsync(currentUser, members, request.LedgerId, cancellationToken);
}

internal sealed class GetLedgerQueryHandler(ILedgerRepository ledgers) : IQueryHandler<GetLedgerQuery, LedgerDto>
{
    public async Task<LedgerDto> HandleAsync(GetLedgerQuery request, CancellationToken cancellationToken)
    {
        var ledger = await ledgers.GetByIdAsync(request.LedgerId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("Ledger", request.LedgerId);
        return ledger.ToDto();
    }
}

internal sealed class ListLedgerMembersAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<ListLedgerMembersQuery>
{
    public Task<AuthorizationResult> AuthorizeAsync(ListLedgerMembersQuery request, CancellationToken cancellationToken) =>
        LedgerMembership.RequireMemberAsync(currentUser, members, request.LedgerId, cancellationToken);
}

internal sealed class ListLedgerMembersQueryHandler(ILedgerMemberRepository members)
    : IQueryHandler<ListLedgerMembersQuery, IReadOnlyList<LedgerMemberDto>>
{
    public async Task<IReadOnlyList<LedgerMemberDto>> HandleAsync(ListLedgerMembersQuery request, CancellationToken cancellationToken)
    {
        var rows = await members.ListByLedgerAsync(request.LedgerId, cancellationToken).ConfigureAwait(false);
        return rows.Select(m => m.ToDto()).ToList();
    }
}