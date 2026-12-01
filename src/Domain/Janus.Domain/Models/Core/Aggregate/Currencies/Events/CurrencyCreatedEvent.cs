using Common.Domain.Events;

namespace Janus.Domain.Models.Core.Aggregate.Currencies.Events;

/// <summary>
/// Raised when a platform currency row is created.
/// </summary>
public sealed record CurrencyCreatedEvent(string CurrencyCode, DateTimeOffset OccurredAtUtc)
    : DomainEvent(OccurredAtUtc);