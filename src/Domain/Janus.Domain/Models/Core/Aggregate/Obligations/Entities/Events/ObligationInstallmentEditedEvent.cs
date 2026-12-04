using Common.Domain.Events;

namespace Janus.Domain.Models.Core.Aggregate.Obligations.Entities.Events;

/// <summary>Raised when an installment line mutates.</summary>
public sealed record ObligationInstallmentEditedEvent(
    Guid LedgerId,
    Guid ObligationId,
    Guid InstallmentId,
    DateTimeOffset OccurredAtUtc) : DomainEvent(OccurredAtUtc);