using Common.Domain.Events;

namespace Janus.Domain.Models.Core.Aggregate.Ingestion.Events;

public sealed record IngestionAnomalyFlagEditedEvent(
    Guid LedgerId,
    Guid FlagId,
    DateTimeOffset OccurredAtUtc) : DomainEvent(OccurredAtUtc);