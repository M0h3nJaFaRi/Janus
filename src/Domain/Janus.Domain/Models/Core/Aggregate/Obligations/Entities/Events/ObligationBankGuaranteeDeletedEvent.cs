using Common.Domain.Events;

namespace Janus.Domain.Models.Core.Aggregate.Obligations.Entities.Events;

/// <summary>Raised when bank-guarantee details are soft-deleted.</summary>
public sealed record ObligationBankGuaranteeDeletedEvent(
    Guid LedgerId,
    Guid ObligationId,
    DateTimeOffset OccurredAtUtc) : DomainEvent(OccurredAtUtc);