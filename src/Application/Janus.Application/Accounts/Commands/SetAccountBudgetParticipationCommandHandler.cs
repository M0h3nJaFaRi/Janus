using Common.Application.Authorization.Abstraction;
using Common.Application.Authorization.Contracts;
using Common.Application.Cqrs.Abstractions.Commands.Handler;
using Common.Domain.Exceptions.Adapters;
using Janus.Application.Accounts;
using Janus.Application.Contracts.Accounts;
using Janus.Application.Contracts.Accounts.SetBudgetParticipation;
using Janus.Application.Contracts.Persistence;
using Janus.Application.Ledgers;
using Janus.Domain.Models.Core.Aggregate.Accounts.Enums;
using Janus.Domain.Models.Core.Aggregate.Accounts.Repository;
using Janus.Domain.Models.Core.Aggregate.Ledgers.Enums;
using Janus.Domain.Models.Core.Aggregate.Ledgers.Repository;

namespace Janus.Application.Accounts.Commands;

internal sealed class SetAccountBudgetParticipationAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<SetAccountBudgetParticipationCommand>
{
    public Task<AuthorizationResult> AuthorizeAsync(SetAccountBudgetParticipationCommand request, CancellationToken cancellationToken) =>
        LedgerMembership.RequireRoleAsync(
            currentUser,
            members,
            request.LedgerId,
            cancellationToken,
            LedgerMemberRole.Owner,
            LedgerMemberRole.Editor);
}

internal sealed class SetAccountBudgetParticipationCommandHandler(
    IAccountRepository accounts,
    IJanusUnitOfWork unitOfWork) : ICommandHandler<SetAccountBudgetParticipationCommand, AccountDto>
{
    public async Task<AccountDto> HandleAsync(SetAccountBudgetParticipationCommand request, CancellationToken cancellationToken)
    {
        var account = await accounts.GetByIdForUpdateAsync(request.LedgerId, request.AccountId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("Account", request.AccountId);

        if (account.Type != AccountType.Asset)
            throw new InvalidOperationException("Budget participation applies only to asset accounts.");

        account.SetBudgetParticipation(request.Participation.ToDomain());
        await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return account.ToDto();
    }
}