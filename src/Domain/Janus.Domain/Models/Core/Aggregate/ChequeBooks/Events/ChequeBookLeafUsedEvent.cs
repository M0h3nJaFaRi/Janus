using Common.Domain.Events;

namespace Janus.Domain.Models.Core.Aggregate.ChequeBooks.Events;

/// <summary>Raised when a leaf is linked to an issued-cheque obligation.</summary>
public sealed record ChequeBookLeafUsedEvent(
    Guid LedgerId,
    Guid ChequeBookId,
    Guid ChequeLeafId,
    Guid IssuedChequeObligationId,
    DateTimeOffset OccurredAtUtc) : DomainEvent(OccurredAtUtc);