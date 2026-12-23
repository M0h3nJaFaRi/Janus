using Common.Domain.Events;

namespace Janus.Domain.Models.Core.Aggregate.Counterparties.Events;

/// <summary>Raised when a ledger counterparty is created.</summary>
public sealed record LedgerCounterpartyCreatedEvent(Guid LedgerId, Guid CounterpartyId, DateTimeOffset OccurredAtUtc)
    : DomainEvent(OccurredAtUtc);