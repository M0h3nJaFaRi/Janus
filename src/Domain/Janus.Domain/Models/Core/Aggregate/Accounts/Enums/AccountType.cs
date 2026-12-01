using System.ComponentModel;

namespace Janus.Domain.Models.Core.Aggregate.Accounts.Enums;

/// <summary>
/// Chart-of-accounts classification (LED-08).
/// </summary>
public enum AccountType : byte
{
    /// <summary>Resources owned by the ledger.</summary>
    [Description("دارایی")]
    Asset = 0,

    /// <summary>Obligations owed by the ledger.</summary>
    [Description("بدهی")]
    Liability = 1,

    /// <summary>Owner's equity.</summary>
    [Description("حقوق صاحبان سهام")]
    Equity = 2,

    /// <summary>Revenue accounts.</summary>
    [Description("درآمد")]
    Income = 3,

    /// <summary>Expense accounts.</summary>
    [Description("هزینه")]
    Expense = 4,
}