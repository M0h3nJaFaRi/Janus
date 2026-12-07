using Common.Domain.Events;

namespace Janus.Domain.Models.Core.Aggregate.Tags.Events;

/// <summary>
/// Raised when a transaction tag is created.
/// </summary>
public sealed record TransactionTagCreatedEvent(Guid LedgerId, Guid TransactionTagId, DateTimeOffset OccurredAtUtc)
    : DomainEvent(OccurredAtUtc);