using Common.Domain.Events;

namespace Janus.Domain.Models.Core.Aggregate.ChequeBooks.Events;

/// <summary>Raised when cheque book metadata is edited.</summary>
public sealed record ChequeBookEditedEvent(
    Guid LedgerId,
    Guid ChequeBookId,
    DateTimeOffset OccurredAtUtc) : DomainEvent(OccurredAtUtc);