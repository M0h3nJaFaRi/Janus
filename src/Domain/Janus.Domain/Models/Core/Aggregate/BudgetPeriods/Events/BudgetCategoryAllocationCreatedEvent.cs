using Common.Domain.Events;

namespace Janus.Domain.Models.Core.Aggregate.BudgetPeriods.Events;

/// <summary>Raised when a category allocation is created.</summary>
public sealed record BudgetCategoryAllocationCreatedEvent(Guid LedgerId, Guid AllocationId, DateTimeOffset OccurredAtUtc)
    : DomainEvent(OccurredAtUtc);