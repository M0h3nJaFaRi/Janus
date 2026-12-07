using Common.Domain.Events;

namespace Janus.Domain.Models.Core.Aggregate.Categories.Events;

/// <summary>
/// Raised when a transaction category is edited.
/// </summary>
public sealed record TransactionCategoryEditedEvent(Guid LedgerId, Guid TransactionCategoryId, DateTimeOffset OccurredAtUtc)
    : DomainEvent(OccurredAtUtc);