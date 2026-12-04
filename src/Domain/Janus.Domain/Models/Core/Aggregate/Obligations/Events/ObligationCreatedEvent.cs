using Common.Domain.Events;
using Janus.Domain.Models.Core.Aggregate.Obligations.Enums;

namespace Janus.Domain.Models.Core.Aggregate.Obligations.Events;

/// <summary>Raised when an obligation is created.</summary>
public sealed record ObligationCreatedEvent(
    Guid LedgerId,
    Guid ObligationId,
    ObligationKind Kind,
    ObligationDirection Direction,
    DateTimeOffset OccurredAtUtc) : DomainEvent(OccurredAtUtc);