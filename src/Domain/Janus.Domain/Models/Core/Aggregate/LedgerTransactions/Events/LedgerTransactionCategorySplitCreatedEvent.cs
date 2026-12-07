using Common.Domain.Events;

namespace Janus.Domain.Models.Core.Aggregate.LedgerTransactions.Events;

/// <summary>
/// Raised when a category split row is added to a ledger transaction.
/// </summary>
public sealed record LedgerTransactionCategorySplitCreatedEvent(
    Guid LedgerId,
    Guid LedgerTransactionId,
    Guid SplitId,
    DateTimeOffset OccurredAtUtc)
    : DomainEvent(OccurredAtUtc);