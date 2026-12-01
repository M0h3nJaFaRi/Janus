using Janus.Domain.Models.Core.Events;

namespace Janus.Domain.Models.Core.Aggregate.Ledgers.Entities.Events;

/// <summary>
/// Raised when a ledger membership is soft-deleted.
/// </summary>
public sealed record LedgerMemberDeletedEvent(
    Guid LedgerId,
    Guid LedgerMemberId,
    DateTimeOffset OccurredAtUtc)
    : JanusDomainEvent(OccurredAtUtc);