using Common.Application.Authorization.Abstraction;
using Common.Application.Authorization.Contracts;
using Common.Application.Cqrs.Abstractions.Queries.Handler;
using Common.Domain.Exceptions.Adapters;
using Janus.Application.Accounts;
using Janus.Application.Contracts.Accounts;
using Janus.Application.Contracts.Accounts.GetAccount;
using Janus.Application.Contracts.Accounts.ListAccounts;
using Janus.Application.Ledgers;
using Janus.Domain.Models.Core.Aggregate.Accounts.Repository;
using Janus.Domain.Models.Core.Aggregate.Ledgers.Repository;

namespace Janus.Application.Accounts.Queries;

internal sealed class ListAccountsAuthorizationPolicy(
  ICurrentUserAccessor currentUser,
  ILedgerMemberRepository members) : IAuthorizationPolicy<ListAccountsQuery>
{
  public Task<AuthorizationResult> AuthorizeAsync(ListAccountsQuery request, CancellationToken cancellationToken) =>
    LedgerMembership.RequireMemberAsync(currentUser, members, request.LedgerId, cancellationToken);
}

internal sealed class ListAccountsQueryHandler(IAccountRepository accounts)
  : IQueryHandler<ListAccountsQuery, IReadOnlyList<AccountDto>>
{
  public async Task<IReadOnlyList<AccountDto>> HandleAsync(ListAccountsQuery request, CancellationToken cancellationToken)
  {
    var rows = await accounts.ListForLedgerAsync(request.LedgerId, cancellationToken).ConfigureAwait(false);
    return rows.Select(a => a.ToDto()).ToList();
  }
}

internal sealed class GetAccountAuthorizationPolicy(
  ICurrentUserAccessor currentUser,
  ILedgerMemberRepository members) : IAuthorizationPolicy<GetAccountQuery>
{
  public Task<AuthorizationResult> AuthorizeAsync(GetAccountQuery request, CancellationToken cancellationToken) =>
    LedgerMembership.RequireMemberAsync(currentUser, members, request.LedgerId, cancellationToken);
}

internal sealed class GetAccountQueryHandler(IAccountRepository accounts) : IQueryHandler<GetAccountQuery, AccountDto>
{
  public async Task<AccountDto> HandleAsync(GetAccountQuery request, CancellationToken cancellationToken)
  {
    var account = await accounts.GetByIdAsync(request.LedgerId, request.AccountId, cancellationToken).ConfigureAwait(false)
      ?? throw new NotFoundException("Account", request.AccountId);
    return account.ToDto();
  }
}