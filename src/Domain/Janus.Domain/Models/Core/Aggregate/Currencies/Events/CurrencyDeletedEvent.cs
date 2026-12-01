using Common.Domain.Events;

namespace Janus.Domain.Models.Core.Aggregate.Currencies.Events;

/// <summary>
/// Raised when a platform currency is soft-deleted.
/// </summary>
public sealed record CurrencyDeletedEvent(string CurrencyCode, DateTimeOffset OccurredAtUtc)
    : DomainEvent(OccurredAtUtc);