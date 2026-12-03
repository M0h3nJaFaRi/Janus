using Common.Domain.Events;

namespace Janus.Domain.Models.Core.Aggregate.LedgerRecurringRules.Events;

/// <summary>Raised when a recurring rule is edited.</summary>
public sealed record LedgerRecurringRuleEditedEvent(Guid LedgerId, Guid RuleId, DateTimeOffset OccurredAtUtc)
    : DomainEvent(OccurredAtUtc);