using Janus.Application.Contracts.Accounts;
using Janus.Application.Contracts.Accounts.Enums;
using Janus.Domain.Models.Core.Aggregate.Accounts;
using Janus.Domain.Models.Core.Aggregate.Accounts.Enums;

namespace Janus.Application.Accounts;

internal static class AccountMapping
{
  public static AccountDto ToDto(this Account account) =>
    new(
      account.Id,
      account.LedgerId,
      account.Name,
      account.Code,
      (AccountTypeApi)account.Type,
      account.LiquidKind is null ? null : (LiquidAccountKindApi)account.LiquidKind,
      account.LiabilityKind is null ? null : (LiabilityAccountKindApi)account.LiabilityKind,
      account.BudgetParticipation is null ? null : (BudgetParticipationApi)account.BudgetParticipation,
      account.CurrencyCode,
      account.IsSystem);

  public static AccountType ToDomain(this AccountTypeApi type) => (AccountType)type;

  public static LiquidAccountKind ToDomain(this LiquidAccountKindApi kind) => (LiquidAccountKind)kind;

  public static LiabilityAccountKind? ToDomain(this LiabilityAccountKindApi? kind) =>
    kind is null ? null : (LiabilityAccountKind)kind;

  public static BudgetParticipation? ToDomain(this BudgetParticipationApi? participation) =>
    participation is null ? null : (BudgetParticipation)participation;

  public static BudgetParticipation ToDomain(this BudgetParticipationApi participation) =>
    (BudgetParticipation)participation;
}