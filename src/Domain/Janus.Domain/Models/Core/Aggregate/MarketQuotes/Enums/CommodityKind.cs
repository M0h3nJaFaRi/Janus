namespace Janus.Domain.Models.Core.Aggregate.MarketQuotes.Enums;

/// <summary>Supported commodity quote kinds for net-worth bases (AST-08).</summary>
public enum CommodityKind : byte
{
    /// <summary>Price per gram of gold in quote currency.</summary>
    GoldGram = 0,
}