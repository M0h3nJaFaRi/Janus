using Common.Domain.Events;

namespace Janus.Domain.Models.Core.Aggregate.Obligations.Entities.Events;

/// <summary>Raised when insurance policy details are created.</summary>
public sealed record ObligationInsurancePolicyCreatedEvent(
    Guid LedgerId,
    Guid ObligationId,
    DateOnly PremiumDueOn,
    decimal PremiumAmount,
    DateTimeOffset OccurredAtUtc) : DomainEvent(OccurredAtUtc);