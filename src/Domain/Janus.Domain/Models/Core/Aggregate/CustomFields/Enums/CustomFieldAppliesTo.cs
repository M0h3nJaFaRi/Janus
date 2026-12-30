using System.ComponentModel;

namespace Janus.Domain.Models.Core.Aggregate.CustomFields.Enums;

/// <summary>
/// Entity type a custom field definition can attach to.
/// </summary>
public enum CustomFieldAppliesTo : byte
{
    /// <summary>User-facing ledger transaction (income, expense, transfer).</summary>
    [Description("تراکنش")]
    LedgerTransaction = 0,
}