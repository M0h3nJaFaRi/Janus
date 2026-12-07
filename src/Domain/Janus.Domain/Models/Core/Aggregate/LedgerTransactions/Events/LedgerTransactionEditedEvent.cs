using Common.Domain.Events;

namespace Janus.Domain.Models.Core.Aggregate.LedgerTransactions.Events;

/// <summary>
/// Raised when a ledger transaction facade is edited.
/// </summary>
public sealed record LedgerTransactionEditedEvent(
    Guid LedgerId,
    Guid LedgerTransactionId,
    DateTimeOffset OccurredAtUtc)
    : DomainEvent(OccurredAtUtc);