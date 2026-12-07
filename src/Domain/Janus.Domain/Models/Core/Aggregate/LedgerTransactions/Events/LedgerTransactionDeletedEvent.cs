using Common.Domain.Events;

namespace Janus.Domain.Models.Core.Aggregate.LedgerTransactions.Events;

/// <summary>
/// Raised when a ledger transaction facade is soft-deleted.
/// </summary>
public sealed record LedgerTransactionDeletedEvent(
    Guid LedgerId,
    Guid LedgerTransactionId,
    DateTimeOffset OccurredAtUtc)
    : DomainEvent(OccurredAtUtc);