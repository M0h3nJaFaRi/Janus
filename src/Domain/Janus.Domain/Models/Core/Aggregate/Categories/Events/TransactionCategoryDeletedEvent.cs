using Common.Domain.Events;

namespace Janus.Domain.Models.Core.Aggregate.Categories.Events;

/// <summary>
/// Raised when a transaction category is soft-deleted.
/// </summary>
public sealed record TransactionCategoryDeletedEvent(Guid LedgerId, Guid TransactionCategoryId, DateTimeOffset OccurredAtUtc)
    : DomainEvent(OccurredAtUtc);