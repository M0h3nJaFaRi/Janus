using System.ComponentModel;

namespace Janus.Domain.Models.Core.Aggregate.Assets.Enums;

/// <summary>Depreciation calculation method (AST-05).</summary>
public enum DepreciationMethod : byte
{
    /// <summary>Equal charge each period.</summary>
    [Description("خط مستقیم")]
    StraightLine = 0,

    /// <summary>Accelerated declining balance per period.</summary>
    [Description("نزولی")]
    DecliningBalance = 1,
}