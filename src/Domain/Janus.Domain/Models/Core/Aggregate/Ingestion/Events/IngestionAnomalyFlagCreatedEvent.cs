using Common.Domain.Events;

namespace Janus.Domain.Models.Core.Aggregate.Ingestion.Events;

public sealed record IngestionAnomalyFlagCreatedEvent(
    Guid LedgerId,
    Guid FlagId,
    DateTimeOffset OccurredAtUtc) : DomainEvent(OccurredAtUtc);