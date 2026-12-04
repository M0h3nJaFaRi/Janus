namespace Janus.Application.Contracts.Obligations;

/// <summary>Payable vs. receivable commitment (OBL-01, OBL-14).</summary>
public enum ObligationDirectionApi : byte
{
    Payable = 0,
    Receivable = 1,
}

/// <summary>Installment line lifecycle (ADR 0010).</summary>
public enum InstallmentStatusApi : byte
{
    Scheduled = 0,
    Due = 1,
    Paid = 2,
    Overdue = 3,
    Prepaid = 4,
}

/// <summary>Payable issued cheque lifecycle (OBL-02).</summary>
public enum IssuedChequeStatusApi : byte
{
    Draft = 1,
    Issued = 2,
    Presented = 3,
    Cleared = 4,
    Bounced = 5,
    Cancelled = 6,
}

/// <summary>Receivable cheque lifecycle (OBL-03).</summary>
public enum ReceivedChequeStatusApi : byte
{
    Received = 1,
    Deposited = 2,
    Cleared = 3,
    Bounced = 4,
    Endorsed = 5,
    Returned = 6,
}

/// <summary>Payable promissory note lifecycle (OBL-04).</summary>
public enum PayablePromissoryNoteStatusApi : byte
{
    Draft = 1,
    Issued = 2,
    Due = 3,
    Settled = 4,
    Defaulted = 5,
    Cancelled = 6,
}

/// <summary>Receivable promissory note lifecycle (OBL-04).</summary>
public enum ReceivablePromissoryNoteStatusApi : byte
{
    Received = 1,
    Due = 2,
    Collected = 3,
    Defaulted = 4,
    Returned = 5,
}

/// <summary>Bank guarantee lifecycle (OBL-05).</summary>
public enum BankGuaranteeStatusApi : byte
{
    Issued = 1,
    Active = 2,
    Expired = 3,
    Released = 4,
}

/// <summary>Cheque book leaf availability (OBL-06).</summary>
public enum ChequeLeafStatusApi : byte
{
    Available = 1,
    Used = 2,
    Spoiled = 3,
}

/// <summary>Utility bill lifecycle (OBL-07).</summary>
public enum UtilityBillStatusApi : byte
{
    Registered = 0,
    Due = 1,
    Paid = 2,
    Overdue = 3,
    Cancelled = 4,
}

/// <summary>Subscription billing lifecycle (OBL-08).</summary>
public enum SubscriptionStatusApi : byte
{
    Active = 0,
    BillingDue = 1,
    Paid = 2,
    Overdue = 3,
    Cancelled = 4,
}

/// <summary>Insurance policy premium lifecycle (OBL-09).</summary>
public enum InsurancePolicyStatusApi : byte
{
    InForce = 0,
    PremiumDue = 1,
    Paid = 2,
    Lapsed = 3,
    Expired = 4,
    Cancelled = 5,
}