using Common.Domain.Events;

namespace Janus.Domain.Models.Core.Aggregate.LedgerTransactions.Events;

/// <summary>
/// Raised when a ledger transaction facade is created.
/// </summary>
public sealed record LedgerTransactionCreatedEvent(
    Guid LedgerId,
    Guid LedgerTransactionId,
    DateTimeOffset OccurredAtUtc)
    : DomainEvent(OccurredAtUtc);