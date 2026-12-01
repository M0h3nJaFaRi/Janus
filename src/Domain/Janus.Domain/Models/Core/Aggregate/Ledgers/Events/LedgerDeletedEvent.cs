using Common.Domain.Events;

namespace Janus.Domain.Models.Core.Aggregate.Ledgers.Events;

/// <summary>
/// Raised when a ledger is soft-deleted.
/// </summary>
public sealed record LedgerDeletedEvent(Guid LedgerId, DateTimeOffset OccurredAtUtc)
    : DomainEvent(OccurredAtUtc);