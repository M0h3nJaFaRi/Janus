using Common.Domain.Events;

namespace Janus.Domain.Models.Core.Aggregate.LedgerRecurringRules.Events;

/// <summary>Raised when a recurring rule is deleted.</summary>
public sealed record LedgerRecurringRuleDeletedEvent(Guid LedgerId, Guid RuleId, DateTimeOffset OccurredAtUtc)
    : DomainEvent(OccurredAtUtc);