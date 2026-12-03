using Common.Domain.Events;

namespace Janus.Domain.Models.Core.Aggregate.BudgetEnvelopes.Events;

/// <summary>
/// Raised when a budget envelope is updated.
/// </summary>
public sealed record BudgetEnvelopeEditedEvent(Guid LedgerId, Guid BudgetEnvelopeId, DateTimeOffset OccurredAtUtc)
    : DomainEvent(OccurredAtUtc);