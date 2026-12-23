using Common.Domain.Events;

namespace Janus.Domain.Models.Core.Aggregate.Counterparties.Events;

/// <summary>Raised when a counterparty loan entry is soft-deleted.</summary>
public sealed record CounterpartyLoanEntryDeletedEvent(Guid LedgerId, Guid LoanEntryId, DateTimeOffset OccurredAtUtc)
    : DomainEvent(OccurredAtUtc);