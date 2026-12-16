using Common.Domain.Events;

namespace Janus.Domain.Models.Core.Aggregate.SavedSearches.Events;

public sealed record LedgerSavedSearchFilterEditedEvent(
    Guid LedgerId,
    Guid FilterId,
    DateTimeOffset OccurredAtUtc) : DomainEvent(OccurredAtUtc);