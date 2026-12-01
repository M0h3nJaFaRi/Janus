using Janus.Domain.Models.Core.Events;

namespace Janus.Domain.Models.Core.Aggregate.Ledgers.Entities.Events;

/// <summary>
/// Raised when a user is added as a member of a ledger.
/// </summary>
public sealed record LedgerMemberCreatedEvent(
    Guid LedgerId,
    Guid LedgerMemberId,
    DateTimeOffset OccurredAtUtc)
    : JanusDomainEvent(OccurredAtUtc);