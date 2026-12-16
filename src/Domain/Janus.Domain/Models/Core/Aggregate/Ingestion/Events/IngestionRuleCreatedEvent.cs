using Common.Domain.Events;

namespace Janus.Domain.Models.Core.Aggregate.Ingestion.Events;

/// <summary>Raised when a ledger ingestion rule is created.</summary>
public sealed record IngestionRuleCreatedEvent(Guid LedgerId, Guid RuleId, DateTimeOffset OccurredAtUtc)
    : DomainEvent(OccurredAtUtc);