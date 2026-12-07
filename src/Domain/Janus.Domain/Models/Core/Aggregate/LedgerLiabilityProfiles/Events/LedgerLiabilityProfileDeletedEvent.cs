using Common.Domain.Events;

namespace Janus.Domain.Models.Core.Aggregate.LedgerLiabilityProfiles.Events;

/// <summary>
/// Raised when a liability profile is soft-deleted.
/// </summary>
public sealed record LedgerLiabilityProfileDeletedEvent(
    Guid LedgerId,
    Guid LedgerLiabilityProfileId,
    DateTimeOffset OccurredAtUtc)
    : DomainEvent(OccurredAtUtc);