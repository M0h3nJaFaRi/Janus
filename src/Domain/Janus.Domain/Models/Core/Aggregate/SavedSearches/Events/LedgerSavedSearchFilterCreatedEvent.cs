using Common.Domain.Events;

namespace Janus.Domain.Models.Core.Aggregate.SavedSearches.Events;

public sealed record LedgerSavedSearchFilterCreatedEvent(
    Guid LedgerId,
    Guid FilterId,
    DateTimeOffset OccurredAtUtc) : DomainEvent(OccurredAtUtc);