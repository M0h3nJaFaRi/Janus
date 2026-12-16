using Common.Domain.Events;

namespace Janus.Domain.Models.Core.Aggregate.SavedSearches.Events;

public sealed record LedgerSavedSearchFilterDeletedEvent(
    Guid LedgerId,
    Guid FilterId,
    DateTimeOffset OccurredAtUtc) : DomainEvent(OccurredAtUtc);