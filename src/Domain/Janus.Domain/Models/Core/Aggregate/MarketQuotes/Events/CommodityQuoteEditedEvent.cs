using Common.Domain.Events;

namespace Janus.Domain.Models.Core.Aggregate.MarketQuotes.Events;

/// <summary>
/// Raised when a commodity quote is corrected.
/// </summary>
public sealed record CommodityQuoteEditedEvent(
    Guid? LedgerId,
    Guid CommodityQuoteId,
    DateTimeOffset OccurredAtUtc) : DomainEvent(OccurredAtUtc);