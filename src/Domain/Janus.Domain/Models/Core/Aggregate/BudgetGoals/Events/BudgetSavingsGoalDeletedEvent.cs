using Common.Domain.Events;

namespace Janus.Domain.Models.Core.Aggregate.BudgetGoals.Events;

/// <summary>Raised when a savings goal is deleted.</summary>
public sealed record BudgetSavingsGoalDeletedEvent(Guid LedgerId, Guid GoalId, DateTimeOffset OccurredAtUtc)
    : DomainEvent(OccurredAtUtc);