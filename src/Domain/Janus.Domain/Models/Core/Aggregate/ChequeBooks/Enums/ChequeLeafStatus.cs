namespace Janus.Domain.Models.Core.Aggregate.ChequeBooks.Enums;

/// <summary>Per-leaf availability in a cheque book (OBL-06).</summary>
public enum ChequeLeafStatus : byte
{
    /// <summary>Unused leaf ready for issuance.</summary>
    Available = 1,

    /// <summary>Linked to a draft or issued cheque obligation.</summary>
    Used = 2,

    /// <summary>Physically voided or spoiled; cannot be issued.</summary>
    Spoiled = 3,
}