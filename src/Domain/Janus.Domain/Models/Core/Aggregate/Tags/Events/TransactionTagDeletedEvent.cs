using Common.Domain.Events;

namespace Janus.Domain.Models.Core.Aggregate.Tags.Events;

/// <summary>
/// Raised when a transaction tag is soft-deleted.
/// </summary>
public sealed record TransactionTagDeletedEvent(Guid LedgerId, Guid TransactionTagId, DateTimeOffset OccurredAtUtc)
    : DomainEvent(OccurredAtUtc);