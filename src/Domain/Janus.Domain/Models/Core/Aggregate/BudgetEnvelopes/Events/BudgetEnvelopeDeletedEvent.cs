using Common.Domain.Events;

namespace Janus.Domain.Models.Core.Aggregate.BudgetEnvelopes.Events;

/// <summary>
/// Raised when a budget envelope is soft-deleted.
/// </summary>
public sealed record BudgetEnvelopeDeletedEvent(Guid LedgerId, Guid BudgetEnvelopeId, DateTimeOffset OccurredAtUtc)
    : DomainEvent(OccurredAtUtc);