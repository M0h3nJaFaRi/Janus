using System.ComponentModel;

namespace Janus.Domain.Models.Core.Aggregate.Obligations.Enums;

/// <summary>Discriminator for obligation specialization (M3).</summary>
public enum ObligationKind : byte
{
    /// <summary>Fixed schedule of installment lines (OBL-01 / OBL-14).</summary>
    [Description("اقساط")]
    InstallmentPlan = 1,

    /// <summary>Payable post-dated cheque issued by the ledger (OBL-02).</summary>
    [Description("چک صادره")]
    IssuedCheque = 2,

    /// <summary>Receivable cheque held by the ledger (OBL-03).</summary>
    [Description("چک دریافتی")]
    ReceivedCheque = 3,

    /// <summary>Promissory note payable or receivable (OBL-04).</summary>
    [Description("سفته")]
    PromissoryNote = 4,

    /// <summary>Bank guarantee issued by a bank (OBL-05).</summary>
    [Description("ضمانت‌نامه")]
    BankGuarantee = 5,

    /// <summary>Utility bill with bill/payment identifiers (OBL-07).</summary>
    [Description("قبض")]
    UtilityBill = 6,

    /// <summary>Recurring subscription (OBL-08).</summary>
    [Description("اشتراک")]
    Subscription = 7,

    /// <summary>Insurance policy premium (OBL-09).</summary>
    [Description("بیمه")]
    InsurancePolicy = 8,
}