using Common.Domain.Events;

namespace Janus.Domain.Models.Core.Aggregate.BudgetEnvelopes.Events;

/// <summary>Raised when envelope funding is edited.</summary>
public sealed record BudgetEnvelopeFundingEditedEvent(Guid LedgerId, Guid FundingId, DateTimeOffset OccurredAtUtc)
    : DomainEvent(OccurredAtUtc);