using Common.Domain.Events;

namespace Janus.Domain.Models.Core.Aggregate.LedgerTransactions.Events;

/// <summary>
/// Raised when a category split row is soft-deleted.
/// </summary>
public sealed record LedgerTransactionCategorySplitDeletedEvent(
    Guid LedgerId,
    Guid LedgerTransactionId,
    Guid SplitId,
    DateTimeOffset OccurredAtUtc)
    : DomainEvent(OccurredAtUtc);