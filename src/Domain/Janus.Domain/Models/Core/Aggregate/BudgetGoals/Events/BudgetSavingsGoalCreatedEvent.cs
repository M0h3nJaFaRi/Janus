using Common.Domain.Events;

namespace Janus.Domain.Models.Core.Aggregate.BudgetGoals.Events;

/// <summary>Raised when a savings goal is created.</summary>
public sealed record BudgetSavingsGoalCreatedEvent(Guid LedgerId, Guid GoalId, DateTimeOffset OccurredAtUtc)
    : DomainEvent(OccurredAtUtc);