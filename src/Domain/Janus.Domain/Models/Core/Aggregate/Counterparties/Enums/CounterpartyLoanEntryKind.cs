using System.ComponentModel;

namespace Janus.Domain.Models.Core.Aggregate.Counterparties.Enums;

/// <summary>
/// Direction of a counterparty loan ledger row (CPT-01).
/// </summary>
public enum CounterpartyLoanEntryKind : byte
{
    /// <summary>They owe the ledger (new receivable).</summary>
    [Description("ثبت طلب")]
    OpenReceivable = 0,

    /// <summary>They paid down receivable (partial or full).</summary>
    [Description("تسویه طلب")]
    SettleReceivable = 1,

    /// <summary>Ledger owes them (new payable).</summary>
    [Description("ثبت بدهی")]
    OpenPayable = 2,

    /// <summary>Ledger paid down payable (partial or full).</summary>
    [Description("تسویه بدهی")]
    SettlePayable = 3,
}