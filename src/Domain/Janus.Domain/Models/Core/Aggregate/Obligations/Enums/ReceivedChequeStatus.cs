using System.ComponentModel;

namespace Janus.Domain.Models.Core.Aggregate.Obligations.Enums;

/// <summary>Lifecycle for receivable cheques (OBL-03).</summary>
public enum ReceivedChequeStatus : byte
{
    /// <summary>Cheque received from payer.</summary>
    [Description("دریافت شده")]
    Received = 1,

    /// <summary>Deposited at bank for collection.</summary>
    [Description("سپرده به بانک")]
    Deposited = 2,

    /// <summary>Funds credited to the ledger.</summary>
    [Description("وصول شده")]
    Cleared = 3,

    /// <summary>Bank returned the cheque unpaid.</summary>
    [Description("برگشتی")]
    Bounced = 4,

    /// <summary>Cheque endorsed to a third party.</summary>
    [Description("واگذار شده")]
    Endorsed = 5,

    /// <summary>Cheque returned to payer without collection.</summary>
    [Description("عودت داده شده")]
    Returned = 6,
}