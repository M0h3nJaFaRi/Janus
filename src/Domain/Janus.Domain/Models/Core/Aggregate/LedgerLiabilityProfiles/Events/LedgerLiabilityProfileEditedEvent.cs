using Common.Domain.Events;

namespace Janus.Domain.Models.Core.Aggregate.LedgerLiabilityProfiles.Events;

/// <summary>Raised when a liability profile is updated.</summary>
public sealed record LedgerLiabilityProfileEditedEvent(Guid LedgerId, Guid LedgerLiabilityProfileId, DateTimeOffset OccurredAtUtc)
    : DomainEvent(OccurredAtUtc);