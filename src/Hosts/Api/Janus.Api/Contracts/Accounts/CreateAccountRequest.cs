using Janus.Application.Contracts.Accounts.Enums;

namespace Janus.Api.Contracts.Accounts;

public sealed record CreateAccountRequest(
  string Name,
  AccountTypeApi Type,
  LiquidAccountKindApi? LiquidKind,
  LiabilityAccountKindApi? LiabilityKind,
  string CurrencyCode,
  string? Code,
  BudgetParticipationApi? BudgetParticipation);