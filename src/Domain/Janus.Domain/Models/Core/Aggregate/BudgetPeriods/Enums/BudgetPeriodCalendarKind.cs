using System.ComponentModel;

namespace Janus.Domain.Models.Core.Aggregate.BudgetPeriods.Enums;

/// <summary>
/// Calendar used to define budget period boundaries for a ledger.
/// </summary>
public enum BudgetPeriodCalendarKind : byte
{
    /// <summary>
    /// Iranian civil Jalali months (default).
    /// </summary>
    [Description("شمسی")]
    Jalali = 0,
}