using Common.Application.Authorization.Abstraction;
using Common.Application.Authorization.Contracts;
using Common.Application.Cqrs.Abstractions.Queries.Handler;
using Common.Domain.Exceptions.Adapters;
using Janus.Application.Contracts.LedgerTransactions;
using Janus.Application.Contracts.LedgerTransactions.GetLedgerTransaction;
using Janus.Application.Contracts.LedgerTransactions.ListLedgerTransactions;
using Janus.Application.LedgerTransactions;
using Janus.Application.Ledgers;
using Janus.Domain.Models.Core.Aggregate.LedgerTransactions.Repository;
using Janus.Domain.Models.Core.Aggregate.Ledgers.Repository;

namespace Janus.Application.LedgerTransactions.Queries;

internal sealed class ListLedgerTransactionsAuthorizationPolicy(
  ICurrentUserAccessor currentUser,
  ILedgerMemberRepository members) : IAuthorizationPolicy<ListLedgerTransactionsQuery>
{
  public Task<AuthorizationResult> AuthorizeAsync(ListLedgerTransactionsQuery request, CancellationToken cancellationToken) =>
    LedgerMembership.RequireMemberAsync(currentUser, members, request.LedgerId, cancellationToken);
}

internal sealed class ListLedgerTransactionsQueryHandler(ILedgerTransactionRepository transactions)
  : IQueryHandler<ListLedgerTransactionsQuery, IReadOnlyList<LedgerTransactionDto>>
{
  public async Task<IReadOnlyList<LedgerTransactionDto>> HandleAsync(
    ListLedgerTransactionsQuery request,
    CancellationToken cancellationToken)
  {
    var rows = await transactions.ListForLedgerAsync(request.LedgerId, cancellationToken).ConfigureAwait(false);
    return rows.Select(t => t.ToDto()).ToList();
  }
}

internal sealed class GetLedgerTransactionAuthorizationPolicy(
  ICurrentUserAccessor currentUser,
  ILedgerMemberRepository members) : IAuthorizationPolicy<GetLedgerTransactionQuery>
{
  public Task<AuthorizationResult> AuthorizeAsync(GetLedgerTransactionQuery request, CancellationToken cancellationToken) =>
    LedgerMembership.RequireMemberAsync(currentUser, members, request.LedgerId, cancellationToken);
}

internal sealed class GetLedgerTransactionQueryHandler(ILedgerTransactionRepository transactions)
  : IQueryHandler<GetLedgerTransactionQuery, LedgerTransactionDto>
{
  public async Task<LedgerTransactionDto> HandleAsync(GetLedgerTransactionQuery request, CancellationToken cancellationToken)
  {
    var row = await transactions.GetByIdAsync(request.LedgerId, request.TransactionId, cancellationToken).ConfigureAwait(false)
      ?? throw new NotFoundException("LedgerTransaction", request.TransactionId);
    return row.ToDto();
  }
}