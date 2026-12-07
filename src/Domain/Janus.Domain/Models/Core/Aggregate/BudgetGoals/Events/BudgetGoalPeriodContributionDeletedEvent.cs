using Common.Domain.Events;

namespace Janus.Domain.Models.Core.Aggregate.BudgetGoals.Events;

/// <summary>Raised when a goal period contribution is soft-deleted.</summary>
public sealed record BudgetGoalPeriodContributionDeletedEvent(Guid LedgerId, Guid ContributionId, DateTimeOffset OccurredAtUtc)
    : DomainEvent(OccurredAtUtc);