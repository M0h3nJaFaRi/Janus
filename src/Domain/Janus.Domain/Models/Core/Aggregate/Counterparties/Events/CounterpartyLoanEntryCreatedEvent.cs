using Common.Domain.Events;

namespace Janus.Domain.Models.Core.Aggregate.Counterparties.Events;

/// <summary>Raised when a counterparty loan entry is created.</summary>
public sealed record CounterpartyLoanEntryCreatedEvent(Guid LedgerId, Guid LoanEntryId, DateTimeOffset OccurredAtUtc)
    : DomainEvent(OccurredAtUtc);