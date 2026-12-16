using Common.Domain.Events;

namespace Janus.Domain.Models.Core.Aggregate.Ingestion.Events;

public sealed record ReconciliationSessionCreatedEvent(
    Guid LedgerId,
    Guid SessionId,
    DateTimeOffset OccurredAtUtc) : DomainEvent(OccurredAtUtc);