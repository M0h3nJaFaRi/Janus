using Common.Domain.Events;

namespace Janus.Domain.Models.Core.Aggregate.LedgerRecurringRules.Events;

/// <summary>Raised when a recurring rule is created.</summary>
public sealed record LedgerRecurringRuleCreatedEvent(Guid LedgerId, Guid RuleId, DateTimeOffset OccurredAtUtc)
    : DomainEvent(OccurredAtUtc);