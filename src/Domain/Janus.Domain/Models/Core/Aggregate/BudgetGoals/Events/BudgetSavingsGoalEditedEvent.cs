using Common.Domain.Events;

namespace Janus.Domain.Models.Core.Aggregate.BudgetGoals.Events;

/// <summary>Raised when a savings goal is edited.</summary>
public sealed record BudgetSavingsGoalEditedEvent(Guid LedgerId, Guid GoalId, DateTimeOffset OccurredAtUtc)
    : DomainEvent(OccurredAtUtc);