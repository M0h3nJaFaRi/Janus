using Common.Domain.Events;

namespace Janus.Domain.Models.Core.Aggregate.Counterparties.Events;

/// <summary>Raised when a ledger counterparty is renamed.</summary>
public sealed record LedgerCounterpartyEditedEvent(Guid LedgerId, Guid CounterpartyId, DateTimeOffset OccurredAtUtc)
    : DomainEvent(OccurredAtUtc);