using Common.Domain.Events;

namespace Janus.Domain.Models.Core.Aggregate.Obligations.Entities.Events;

/// <summary>Raised when an installment line is added.</summary>
public sealed record ObligationInstallmentCreatedEvent(
    Guid LedgerId,
    Guid ObligationId,
    Guid InstallmentId,
    int SequenceNumber,
    DateOnly DueOn,
    decimal Amount,
    DateTimeOffset OccurredAtUtc) : DomainEvent(OccurredAtUtc);