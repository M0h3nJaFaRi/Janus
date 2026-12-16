using Common.Domain.Events;

namespace Janus.Domain.Models.Core.Aggregate.Ingestion.Events;

public sealed record IngestionRecurringSuggestionEditedEvent(
    Guid LedgerId,
    Guid SuggestionId,
    DateTimeOffset OccurredAtUtc) : DomainEvent(OccurredAtUtc);