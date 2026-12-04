using Common.Application.Authorization.Abstraction;
using Common.Application.Authorization.Contracts;
using Common.Application.Cqrs.Abstractions.Commands.Handler;
using Janus.Application.Accounts;
using Janus.Application.Contracts.Accounts;
using Janus.Application.Contracts.Accounts.CreateAccount;
using Janus.Application.Contracts.Persistence;
using Janus.Application.Ledgers;
using Janus.Domain.Models.Core.Aggregate.Accounts;
using Janus.Domain.Models.Core.Aggregate.Accounts.Enums;
using Janus.Domain.Models.Core.Aggregate.Accounts.Repository;
using Janus.Domain.Models.Core.Aggregate.Ledgers.Enums;
using Janus.Domain.Models.Core.Aggregate.Ledgers.Repository;

namespace Janus.Application.Accounts.Commands;

internal sealed class CreateAccountAuthorizationPolicy(
  ICurrentUserAccessor currentUser,
  ILedgerMemberRepository members) : IAuthorizationPolicy<CreateAccountCommand>
{
  public Task<AuthorizationResult> AuthorizeAsync(CreateAccountCommand request, CancellationToken cancellationToken) =>
    LedgerMembership.RequireRoleAsync(
      currentUser,
      members,
      request.LedgerId,
      cancellationToken,
      LedgerMemberRole.Owner,
      LedgerMemberRole.Editor);
}

internal sealed class CreateAccountCommandHandler(
  ILedgerRepository ledgers,
  IAccountRepository accounts,
  IJanusUnitOfWork unitOfWork) : ICommandHandler<CreateAccountCommand, AccountDto>
{
  public async Task<AccountDto> HandleAsync(CreateAccountCommand request, CancellationToken cancellationToken)
  {
    _ = await ledgers.ExistsAsync(request.LedgerId, cancellationToken).ConfigureAwait(false)
      ? true
      : throw new Common.Domain.Exceptions.Adapters.NotFoundException("Ledger", request.LedgerId);

    LiquidAccountKind? liquid = request.LiquidKind is null ? null : request.LiquidKind.Value.ToDomain();
    var liability = request.LiabilityKind.ToDomain();
    var account = Account.Create(
      request.LedgerId,
      request.Name,
      request.Type.ToDomain(),
      request.CurrencyCode,
      request.Code,
      liquidKind: liquid,
      liabilityKind: liability,
      budgetParticipation: request.BudgetParticipation.ToDomain(),
      createdBy: null);

    await accounts.AddAsync(account, cancellationToken).ConfigureAwait(false);
    await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

    return account.ToDto();
  }
}