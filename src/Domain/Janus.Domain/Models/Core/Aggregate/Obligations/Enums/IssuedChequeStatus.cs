using System.ComponentModel;

namespace Janus.Domain.Models.Core.Aggregate.Obligations.Enums;

/// <summary>Lifecycle for payable issued cheques (OBL-02).</summary>
public enum IssuedChequeStatus : byte
{
    /// <summary>Cheque recorded but not yet issued to payee.</summary>
    [Description("پیش‌نویس")]
    Draft = 1,

    /// <summary>Cheque handed to payee.</summary>
    [Description("صادر شده")]
    Issued = 2,

    /// <summary>Presented to bank for clearing.</summary>
    [Description("ارائه به بانک")]
    Presented = 3,

    /// <summary>Funds cleared from the drawer account.</summary>
    [Description("وصول شده")]
    Cleared = 4,

    /// <summary>Bank returned the cheque unpaid.</summary>
    [Description("برگشتی")]
    Bounced = 5,

    /// <summary>Cheque voided before or after issue.</summary>
    [Description("ابطال شده")]
    Cancelled = 6,
}