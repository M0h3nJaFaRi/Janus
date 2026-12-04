using Common.Application.Cqrs.Abstractions.Commands;
using Janus.Application.Contracts.Accounts;
using Janus.Application.Contracts.Accounts.Enums;

namespace Janus.Application.Contracts.Accounts.CreateAccount;

public sealed record CreateAccountCommand(
  Guid LedgerId,
  string Name,
  AccountTypeApi Type,
  LiquidAccountKindApi? LiquidKind,
  LiabilityAccountKindApi? LiabilityKind,
  string CurrencyCode,
  string? Code,
  BudgetParticipationApi? BudgetParticipation,
  Guid IdempotencyId) : IIdempotentCommand<AccountDto>;