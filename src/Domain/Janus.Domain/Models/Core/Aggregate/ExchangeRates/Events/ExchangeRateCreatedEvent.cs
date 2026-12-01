using Common.Domain.Events;

namespace Janus.Domain.Models.Core.Aggregate.ExchangeRates.Events;

/// <summary>
/// Raised when an exchange rate snapshot is recorded.
/// </summary>
public sealed record ExchangeRateCreatedEvent(
    Guid? LedgerId,
    Guid ExchangeRateId,
    DateTimeOffset OccurredAtUtc) : DomainEvent(OccurredAtUtc);