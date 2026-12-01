using Janus.Domain.Models.Core.Events;

namespace Janus.Domain.Models.Core.Aggregate.Ledgers.Events;

/// <summary>
/// Raised when a new ledger workspace is created.
/// </summary>
public sealed record LedgerCreatedEvent(Guid LedgerId, DateTimeOffset OccurredAtUtc)
    : JanusDomainEvent(OccurredAtUtc);