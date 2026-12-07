using Common.Domain.Events;

namespace Janus.Domain.Models.Core.Aggregate.Categories.Events;

/// <summary>
/// Raised when a transaction category is created.
/// </summary>
public sealed record TransactionCategoryCreatedEvent(Guid LedgerId, Guid TransactionCategoryId, DateTimeOffset OccurredAtUtc)
    : DomainEvent(OccurredAtUtc);