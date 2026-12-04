using Janus.Application.Contracts.Accounts.Enums;

namespace Janus.Application.Contracts.Accounts;

public sealed record AccountDto(
  ulong Id,
  Guid LedgerId,
  string Name,
  string? Code,
  AccountTypeApi Type,
  LiquidAccountKindApi? LiquidKind,
  LiabilityAccountKindApi? LiabilityKind,
  BudgetParticipationApi? BudgetParticipation,
  string CurrencyCode,
  bool IsSystem);