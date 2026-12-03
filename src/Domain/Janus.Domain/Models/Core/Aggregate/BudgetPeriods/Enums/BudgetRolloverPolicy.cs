using System.ComponentModel;

namespace Janus.Domain.Models.Core.Aggregate.BudgetPeriods.Enums;

/// <summary>
/// How unspent or overspent category balance carries into the next budget period.
/// </summary>
public enum BudgetRolloverPolicy : byte
{
    /// <summary>
    /// Do not carry any balance forward.
    /// </summary>
    [Description("بدون انتقال")]
    Reset = 0,

    /// <summary>
    /// Carry only non-negative remaining balances.
    /// </summary>
    [Description("انتقال مازاد")]
    CarryPositive = 1,

    /// <summary>
    /// Carry only negative remaining balances (debt).
    /// </summary>
    [Description("انتقال کسری")]
    CarryNegative = 2,

    /// <summary>
    /// Carry the full signed remaining balance.
    /// </summary>
    [Description("انتقال کامل")]
    CarryBoth = 3,
}