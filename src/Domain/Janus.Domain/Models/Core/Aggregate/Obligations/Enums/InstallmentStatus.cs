using System.ComponentModel;

namespace Janus.Domain.Models.Core.Aggregate.Obligations.Enums;

/// <summary>Lifecycle of one installment line (ADR 0010).</summary>
public enum InstallmentStatus : byte
{
    /// <summary>Future due date; not yet actionable as due.</summary>
    [Description("برنامه‌ریزی‌شده")]
    Scheduled = 0,

    /// <summary>Due date reached; payment expected.</summary>
    [Description("سررسید")]
    Due = 1,

    /// <summary>Settled with ledger posting.</summary>
    [Description("پرداخت‌شده")]
    Paid = 2,

    /// <summary>Past due without settlement.</summary>
    [Description("معوق")]
    Overdue = 3,

    /// <summary>Settled before due date (early payment).</summary>
    [Description("پیش‌پرداخت")]
    Prepaid = 4,
}