using Common.Domain.Events;

namespace Janus.Domain.Models.Core.Aggregate.Counterparties.Events;

/// <summary>Raised when a ledger counterparty is soft-deleted.</summary>
public sealed record LedgerCounterpartyDeletedEvent(Guid LedgerId, Guid CounterpartyId, DateTimeOffset OccurredAtUtc)
    : DomainEvent(OccurredAtUtc);