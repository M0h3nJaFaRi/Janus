using Common.Domain.Events;

namespace Janus.Domain.Models.Core.Aggregate.BudgetGoals.Events;

/// <summary>Raised when a goal period contribution is edited.</summary>
public sealed record BudgetGoalPeriodContributionEditedEvent(Guid LedgerId, Guid ContributionId, DateTimeOffset OccurredAtUtc)
    : DomainEvent(OccurredAtUtc);