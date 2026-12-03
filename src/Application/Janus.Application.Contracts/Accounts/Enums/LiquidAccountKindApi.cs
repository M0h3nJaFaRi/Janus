namespace Janus.Application.Contracts.Accounts.Enums;

/// <summary>LED-01 liquid account kinds exposed on the API.</summary>
public enum LiquidAccountKindApi : byte
{
  Bank = 0,
  ForeignCurrency = 1,
  Wallet = 2,
  Cash = 3,
}