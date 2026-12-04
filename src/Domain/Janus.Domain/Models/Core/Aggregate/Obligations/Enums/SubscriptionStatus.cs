using System.ComponentModel;

namespace Janus.Domain.Models.Core.Aggregate.Obligations.Enums;

/// <summary>Subscription billing cycle (OBL-08).</summary>
public enum SubscriptionStatus : byte
{
    /// <summary>Subscription active; next bill not yet due.</summary>
    [Description("فعال")]
    Active = 0,

    /// <summary>Billing period due for payment.</summary>
    [Description("سررسید")]
    BillingDue = 1,

    /// <summary>Current period paid with journal posted.</summary>
    [Description("پرداخت‌شده")]
    Paid = 2,

    /// <summary>Payment overdue.</summary>
    [Description("معوق")]
    Overdue = 3,

    /// <summary>Subscription cancelled.</summary>
    [Description("لغو")]
    Cancelled = 4,
}