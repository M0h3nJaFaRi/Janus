using System.ComponentModel;

namespace Janus.Domain.Models.Core.Aggregate.Accounts.Enums;

/// <summary>
/// User-facing liability account classification (LED-12).
/// </summary>
public enum LiabilityAccountKind : byte
{
    /// <summary>Revolving credit card liability.</summary>
    [Description("کارت اعتباری")]
    CreditCard = 0,

    /// <summary>Buy-now-pay-later installment liability.</summary>
    [Description("اعتبار خرید")]
    BuyNowPayLater = 1,
}