using System.ComponentModel;

namespace Common.Presentation.Api.Enums;

/// <summary>
/// Financial market category for quotes and reference data.
/// </summary>
public enum MarketType : byte
{
    /// <summary>
    /// Foreign exchange market.
    /// </summary>
    [Description("بازار ارز")]
    Forex = 1,

    /// <summary>
    /// Cryptocurrency market.
    /// </summary>
    [Description("رمزارز")]
    Crypto = 2,

    /// <summary>
    /// Stock market.
    /// </summary>
    [Description("بورس سهام")]
    Stocks = 3,

    /// <summary>
    /// Exchange-traded fund and metals market.
    /// </summary>
    [Description("فلزات و صندوق")]
    Metals = 4,

    /// <summary>
    /// Commodity market.
    /// </summary>
    [Description("بازار کالا")]
    Commodity = 5,

    /// <summary>
    /// Market index.
    /// </summary>
    [Description("شاخص")]
    Indices = 6,
}