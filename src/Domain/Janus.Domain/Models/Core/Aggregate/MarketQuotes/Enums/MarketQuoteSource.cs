namespace Janus.Domain.Models.Core.Aggregate.MarketQuotes.Enums;

/// <summary>Provenance for manually entered or imported quotes.</summary>
public enum MarketQuoteSource : byte
{
    Manual = 0,
    Api = 1,
}