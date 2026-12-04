using Common.Domain.Events;

namespace Janus.Domain.Models.Core.Aggregate.Obligations.Entities.Events;

/// <summary>Raised when bank-guarantee details are created on an obligation.</summary>
public sealed record ObligationBankGuaranteeCreatedEvent(
    Guid LedgerId,
    Guid ObligationId,
    DateOnly ExpiresOn,
    decimal Amount,
    DateTimeOffset OccurredAtUtc) : DomainEvent(OccurredAtUtc);