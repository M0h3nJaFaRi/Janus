using Common.Domain.Events;

namespace Janus.Domain.Models.Core.Aggregate.MarketQuotes.Events;

/// <summary>
/// Raised when a commodity quote is soft-deleted.
/// </summary>
public sealed record CommodityQuoteDeletedEvent(
    Guid? LedgerId,
    Guid CommodityQuoteId,
    DateTimeOffset OccurredAtUtc) : DomainEvent(OccurredAtUtc);