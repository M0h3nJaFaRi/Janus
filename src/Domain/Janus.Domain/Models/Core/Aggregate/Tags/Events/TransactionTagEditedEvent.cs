using Common.Domain.Events;

namespace Janus.Domain.Models.Core.Aggregate.Tags.Events;

/// <summary>
/// Raised when a transaction tag is edited.
/// </summary>
public sealed record TransactionTagEditedEvent(Guid LedgerId, Guid TransactionTagId, DateTimeOffset OccurredAtUtc)
    : DomainEvent(OccurredAtUtc);