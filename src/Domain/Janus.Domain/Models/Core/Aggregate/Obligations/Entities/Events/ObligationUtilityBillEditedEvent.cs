using Common.Domain.Events;

namespace Janus.Domain.Models.Core.Aggregate.Obligations.Entities.Events;

/// <summary>Raised when utility-bill details change.</summary>
public sealed record ObligationUtilityBillEditedEvent(
    Guid LedgerId,
    Guid ObligationId,
    DateTimeOffset OccurredAtUtc) : DomainEvent(OccurredAtUtc);