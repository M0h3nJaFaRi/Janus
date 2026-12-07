using Common.Domain.Events;

namespace Janus.Domain.Models.Core.Aggregate.LedgerTransactions.Events;

/// <summary>
/// Raised when a tag link is soft-deleted.
/// </summary>
public sealed record LedgerTransactionTagLinkDeletedEvent(
    Guid LedgerId,
    Guid LedgerTransactionId,
    Guid TagLinkId,
    DateTimeOffset OccurredAtUtc)
    : DomainEvent(OccurredAtUtc);