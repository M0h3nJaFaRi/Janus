using System.ComponentModel;

namespace Janus.Domain.Models.Core.Aggregate.Ledgers.Enums;

/// <summary>
/// Authorization role of a user within a ledger workspace.
/// </summary>
public enum LedgerMemberRole : byte
{
    /// <summary>
    /// Full control: settings, members, and all data operations.
    /// </summary>
    [Description("مالک")]
    Owner = 0,

    /// <summary>
    /// Can create and change ledger data but not manage ownership or members.
    /// </summary>
    [Description("ویرایشگر")]
    Editor = 1,

    /// <summary>
    /// Read-only access to ledger data and reports.
    /// </summary>
    [Description("مشاهده‌گر")]
    Viewer = 2,
}