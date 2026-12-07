using Common.Domain.Events;

namespace Janus.Domain.Models.Core.Aggregate.BudgetGoals.Events;

/// <summary>Raised when a round-up rule is created.</summary>
public sealed record BudgetRoundUpRuleCreatedEvent(Guid LedgerId, Guid RuleId, DateTimeOffset OccurredAtUtc)
    : DomainEvent(OccurredAtUtc);