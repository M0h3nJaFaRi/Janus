using Common.Domain.Events;

namespace Janus.Domain.Models.Core.Aggregate.Currencies.Events;

/// <summary>
/// Raised when a platform currency metadata is updated.
/// </summary>
public sealed record CurrencyEditedEvent(string CurrencyCode, DateTimeOffset OccurredAtUtc)
    : DomainEvent(OccurredAtUtc);