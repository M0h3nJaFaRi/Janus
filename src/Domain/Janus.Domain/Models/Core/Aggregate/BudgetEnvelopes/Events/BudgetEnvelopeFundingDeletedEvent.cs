using Common.Domain.Events;

namespace Janus.Domain.Models.Core.Aggregate.BudgetEnvelopes.Events;

/// <summary>Raised when envelope funding is soft-deleted.</summary>
public sealed record BudgetEnvelopeFundingDeletedEvent(Guid LedgerId, Guid FundingId, DateTimeOffset OccurredAtUtc)
    : DomainEvent(OccurredAtUtc);