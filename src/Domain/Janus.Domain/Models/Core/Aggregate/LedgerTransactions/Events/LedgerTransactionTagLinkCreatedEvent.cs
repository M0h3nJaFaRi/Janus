using Common.Domain.Events;

namespace Janus.Domain.Models.Core.Aggregate.LedgerTransactions.Events;

/// <summary>
/// Raised when a tag link is added to a ledger transaction.
/// </summary>
public sealed record LedgerTransactionTagLinkCreatedEvent(
    Guid LedgerId,
    Guid LedgerTransactionId,
    Guid TagLinkId,
    DateTimeOffset OccurredAtUtc)
    : DomainEvent(OccurredAtUtc);