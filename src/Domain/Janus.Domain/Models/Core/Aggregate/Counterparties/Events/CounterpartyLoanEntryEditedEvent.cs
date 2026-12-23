using Common.Domain.Events;

namespace Janus.Domain.Models.Core.Aggregate.Counterparties.Events;

/// <summary>Raised when a counterparty loan entry details change.</summary>
public sealed record CounterpartyLoanEntryEditedEvent(Guid LedgerId, Guid LoanEntryId, DateTimeOffset OccurredAtUtc)
    : DomainEvent(OccurredAtUtc);