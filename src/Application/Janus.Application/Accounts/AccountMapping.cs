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
      account.CurrencyCode,
      account.IsSystem);

  public static AccountType ToDomain(this AccountTypeApi type) => (AccountType)type;

  public static LiquidAccountKind ToDomain(this LiquidAccountKindApi kind) => (LiquidAccountKind)kind;
}