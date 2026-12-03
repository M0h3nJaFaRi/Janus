using System.ComponentModel;

namespace Janus.Domain.Models.Core.Aggregate.Accounts.Enums;

/// <summary>
/// User-facing liquid account classification (LED-01).
/// </summary>
public enum LiquidAccountKind : byte
{
  /// <summary>Bank account.</summary>
  [Description("بانکی")]
  Bank = 0,

  /// <summary>Foreign-currency holdings.</summary>
  [Description("ارزی")]
  ForeignCurrency = 1,

  /// <summary>Digital wallet.</summary>
  [Description("کیف پول")]
  Wallet = 2,

  /// <summary>Cash on hand.</summary>
  [Description("نقدی")]
  Cash = 3,
}