using Common.Domain.Events;

namespace Janus.Domain.Models.Core.Aggregate.LedgerLiabilityProfiles.Events;

/// <summary>Raised when a liability profile is created (LED-12).</summary>
public sealed record LedgerLiabilityProfileCreatedEvent(Guid LedgerId, Guid LedgerLiabilityProfileId, DateTimeOffset OccurredAtUtc)
    : DomainEvent(OccurredAtUtc);