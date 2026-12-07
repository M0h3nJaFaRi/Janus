using Common.Domain.Events;

namespace Janus.Domain.Models.Core.Aggregate.BudgetPeriods.Events;

/// <summary>Raised when a category allocation is soft-deleted.</summary>
public sealed record BudgetCategoryAllocationDeletedEvent(Guid LedgerId, Guid AllocationId, DateTimeOffset OccurredAtUtc)
    : DomainEvent(OccurredAtUtc);