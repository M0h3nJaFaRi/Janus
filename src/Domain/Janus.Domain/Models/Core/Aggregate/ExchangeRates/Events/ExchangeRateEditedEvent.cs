using Common.Domain.Events;

namespace Janus.Domain.Models.Core.Aggregate.ExchangeRates.Events;

/// <summary>
/// Raised when an exchange rate row is updated (corrections only; historical rows prefer append).
/// </summary>
public sealed record ExchangeRateEditedEvent(
    Guid? LedgerId,
    Guid ExchangeRateId,
    DateTimeOffset OccurredAtUtc) : DomainEvent(OccurredAtUtc);