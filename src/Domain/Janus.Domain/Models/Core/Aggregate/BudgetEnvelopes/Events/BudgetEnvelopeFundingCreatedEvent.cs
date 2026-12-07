using Common.Domain.Events;

namespace Janus.Domain.Models.Core.Aggregate.BudgetEnvelopes.Events;

/// <summary>Raised when envelope funding is created.</summary>
public sealed record BudgetEnvelopeFundingCreatedEvent(Guid LedgerId, Guid FundingId, DateTimeOffset OccurredAtUtc)
    : DomainEvent(OccurredAtUtc);