using Janus.Application.Contracts.Accounts.Enums;

namespace Janus.Api.Contracts.Accounts;

public sealed record CreateAccountRequest(
  string Name,
  AccountTypeApi Type,
  LiquidAccountKindApi? LiquidKind,
  string CurrencyCode,
  string? Code);