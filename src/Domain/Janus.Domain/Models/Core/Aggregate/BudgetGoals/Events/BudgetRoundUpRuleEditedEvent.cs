using Common.Domain.Events;

namespace Janus.Domain.Models.Core.Aggregate.BudgetGoals.Events;

/// <summary>Raised when a round-up rule is edited.</summary>
public sealed record BudgetRoundUpRuleEditedEvent(Guid LedgerId, Guid RuleId, DateTimeOffset OccurredAtUtc)
    : DomainEvent(OccurredAtUtc);