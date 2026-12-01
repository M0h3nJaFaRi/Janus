using Janus.Domain.Models.Core.Events;

namespace Janus.Domain.Models.Core.Aggregate.Ledgers.Entities.Events;

/// <summary>
/// Raised when a ledger member's role or attributes change.
/// </summary>
public sealed record LedgerMemberEditedEvent(
    Guid LedgerId,
    Guid LedgerMemberId,
    DateTimeOffset OccurredAtUtc)
    : JanusDomainEvent(OccurredAtUtc);