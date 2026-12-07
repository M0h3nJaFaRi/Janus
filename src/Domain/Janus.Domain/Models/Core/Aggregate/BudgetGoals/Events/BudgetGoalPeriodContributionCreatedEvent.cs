using Common.Domain.Events;

namespace Janus.Domain.Models.Core.Aggregate.BudgetGoals.Events;

/// <summary>Raised when a goal period contribution is created.</summary>
public sealed record BudgetGoalPeriodContributionCreatedEvent(Guid LedgerId, Guid ContributionId, DateTimeOffset OccurredAtUtc)
    : DomainEvent(OccurredAtUtc);