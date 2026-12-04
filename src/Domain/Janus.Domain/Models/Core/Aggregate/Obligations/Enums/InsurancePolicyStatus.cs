using System.ComponentModel;

namespace Janus.Domain.Models.Core.Aggregate.Obligations.Enums;

/// <summary>Insurance policy premium lifecycle (OBL-09).</summary>
public enum InsurancePolicyStatus : byte
{
    /// <summary>Coverage in force; premium not yet due.</summary>
    [Description("معتبر")]
    InForce = 0,

    /// <summary>Premium payment due.</summary>
    [Description("سررسید حق‌بیمه")]
    PremiumDue = 1,

    /// <summary>Premium paid with journal posted.</summary>
    [Description("پرداخت‌شده")]
    Paid = 2,

    /// <summary>Premium unpaid past due.</summary>
    [Description("بلاتکلیف")]
    Lapsed = 3,

    /// <summary>Coverage ended by expiry.</summary>
    [Description("منقضی")]
    Expired = 4,

    /// <summary>Policy cancelled before natural expiry.</summary>
    [Description("لغو")]
    Cancelled = 5,
}