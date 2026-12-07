using Common.Domain.Events;

namespace Janus.Domain.Models.Core.Aggregate.Obligations.Entities.Events;

/// <summary>Raised when an installment line is soft-deleted.</summary>
public sealed record ObligationInstallmentDeletedEvent(
    Guid LedgerId,
    Guid ObligationId,
    Guid InstallmentId,
    DateTimeOffset OccurredAtUtc) : DomainEvent(OccurredAtUtc);