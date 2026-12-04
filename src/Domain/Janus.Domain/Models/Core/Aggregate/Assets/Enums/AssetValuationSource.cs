using System.ComponentModel;

namespace Janus.Domain.Models.Core.Aggregate.Assets.Enums;

/// <summary>Origin of a market-value observation.</summary>
public enum AssetValuationSource : byte
{
    /// <summary>User-entered manual valuation.</summary>
    [Description("دستی")]
    Manual = 0,

    /// <summary>Future external price feed (reserved).</summary>
    [Description("منبع خارجی")]
    ExternalFeed = 1,

    /// <summary>System-derived estimate (reserved).</summary>
    [Description("محاسبه‌شده")]
    Derived = 2,
}