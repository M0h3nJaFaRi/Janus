using Common.Domain.Events;

namespace Janus.Domain.Models.Core.Aggregate.Obligations.Entities.Events;

/// <summary>Raised when utility-bill details are created.</summary>
public sealed record ObligationUtilityBillCreatedEvent(
    Guid LedgerId,
    Guid ObligationId,
    DateOnly DueOn,
    decimal Amount,
    DateTimeOffset OccurredAtUtc) : DomainEvent(OccurredAtUtc);