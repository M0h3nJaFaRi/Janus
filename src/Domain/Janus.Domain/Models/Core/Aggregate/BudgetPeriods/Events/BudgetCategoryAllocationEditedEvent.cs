using Common.Domain.Events;

namespace Janus.Domain.Models.Core.Aggregate.BudgetPeriods.Events;

/// <summary>Raised when a category allocation is edited.</summary>
public sealed record BudgetCategoryAllocationEditedEvent(Guid LedgerId, Guid AllocationId, DateTimeOffset OccurredAtUtc)
    : DomainEvent(OccurredAtUtc);