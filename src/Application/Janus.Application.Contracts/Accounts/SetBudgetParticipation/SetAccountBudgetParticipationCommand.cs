using Common.Application.Cqrs.Abstractions.Commands;
using Janus.Application.Contracts.Accounts;
using Janus.Application.Contracts.Accounts.Enums;

namespace Janus.Application.Contracts.Accounts.SetBudgetParticipation;

public sealed record SetAccountBudgetParticipationCommand(
    Guid LedgerId,
    ulong AccountId,
    BudgetParticipationApi Participation,
    Guid IdempotencyId) : IIdempotentCommand<AccountDto>;