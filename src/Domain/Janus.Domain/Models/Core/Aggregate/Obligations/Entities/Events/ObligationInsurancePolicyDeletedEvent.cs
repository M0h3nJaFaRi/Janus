using Common.Domain.Events;

namespace Janus.Domain.Models.Core.Aggregate.Obligations.Entities.Events;

/// <summary>Raised when insurance policy details are soft-deleted.</summary>
public sealed record ObligationInsurancePolicyDeletedEvent(
    Guid LedgerId,
    Guid ObligationId,
    DateTimeOffset OccurredAtUtc) : DomainEvent(OccurredAtUtc);