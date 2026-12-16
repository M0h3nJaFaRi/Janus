using Common.Domain.Events;

namespace Janus.Domain.Models.Core.Aggregate.Ingestion.Events;

public sealed record ReconciliationSessionEditedEvent(
    Guid LedgerId,
    Guid SessionId,
    DateTimeOffset OccurredAtUtc) : DomainEvent(OccurredAtUtc);