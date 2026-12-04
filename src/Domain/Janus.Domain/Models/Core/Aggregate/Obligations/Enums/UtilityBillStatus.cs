using System.ComponentModel;

namespace Janus.Domain.Models.Core.Aggregate.Obligations.Enums;

/// <summary>Utility bill lifecycle (OBL-07).</summary>
public enum UtilityBillStatus : byte
{
    /// <summary>Bill registered; payment not yet due.</summary>
    [Description("ثبت‌شده")]
    Registered = 0,

    /// <summary>Payment due date reached.</summary>
    [Description("سررسید")]
    Due = 1,

    /// <summary>Bill paid with journal posted.</summary>
    [Description("پرداخت‌شده")]
    Paid = 2,

    /// <summary>Payment overdue.</summary>
    [Description("معوق")]
    Overdue = 3,

    /// <summary>Bill voided before payment.</summary>
    [Description("لغو")]
    Cancelled = 4,
}