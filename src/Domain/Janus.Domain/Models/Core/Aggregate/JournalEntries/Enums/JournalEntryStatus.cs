using System.ComponentModel;

namespace Janus.Domain.Models.Core.Aggregate.JournalEntries.Enums;

/// <summary>
/// Lifecycle of a journal entry (LED-08).
/// </summary>
public enum JournalEntryStatus : byte
{
    /// <summary>Editable; invariants not enforced beyond basic validation.</summary>
    [Description("پیش‌نویس")]
    Draft = 0,

    /// <summary>Immutable; included in ledger integrity checks.</summary>
    [Description("ثبت‌شده")]
    Posted = 1,
}