using Janus.Domain.Models.Core.Events;

namespace Janus.Domain.Models.Core.Aggregate.Ledgers.Events;

/// <summary>
/// Raised when ledger settings such as name or base currency change.
/// </summary>
public sealed record LedgerEditedEvent(Guid LedgerId, DateTimeOffset OccurredAtUtc)
    : JanusDomainEvent(OccurredAtUtc);