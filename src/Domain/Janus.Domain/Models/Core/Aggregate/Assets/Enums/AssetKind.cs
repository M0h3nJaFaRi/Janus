using System.ComponentModel;

namespace Janus.Domain.Models.Core.Aggregate.Assets.Enums;

/// <summary>High-level asset classification for reporting and UX.</summary>
public enum AssetKind : byte
{
    /// <summary>Generic capital asset.</summary>
    [Description("عمومی")]
    Generic = 0,

    /// <summary>Marketable investment or portfolio holding.</summary>
    [Description("سرمایه‌گذاری")]
    Investment = 1,

    /// <summary>Real property.</summary>
    [Description("املاک")]
    Property = 2,

    /// <summary>Bank deposit or term deposit.</summary>
    [Description("سپرده")]
    Deposit = 3,

    /// <summary>Bullion or jewelry tracked by weight and purity.</summary>
    [Description("طلا")]
    Gold = 4,

    /// <summary>Minted coin tracked by weight, purity, and denomination.</summary>
    [Description("سکه")]
    Coin = 5,
}