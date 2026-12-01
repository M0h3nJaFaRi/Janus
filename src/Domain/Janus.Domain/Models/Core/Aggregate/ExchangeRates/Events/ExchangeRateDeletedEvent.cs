using Common.Domain.Events;

namespace Janus.Domain.Models.Core.Aggregate.ExchangeRates.Events;

/// <summary>
/// Raised when an exchange rate row is soft-deleted.
/// </summary>
public sealed record ExchangeRateDeletedEvent(
    Guid? LedgerId,
    Guid ExchangeRateId,
    DateTimeOffset OccurredAtUtc) : DomainEvent(OccurredAtUtc);