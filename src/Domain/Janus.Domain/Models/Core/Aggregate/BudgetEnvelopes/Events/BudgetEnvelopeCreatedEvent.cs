using Common.Domain.Events;

namespace Janus.Domain.Models.Core.Aggregate.BudgetEnvelopes.Events;

/// <summary>
/// Raised when a budget envelope is created.
/// </summary>
public sealed record BudgetEnvelopeCreatedEvent(Guid LedgerId, Guid BudgetEnvelopeId, DateTimeOffset OccurredAtUtc)
    : DomainEvent(OccurredAtUtc);