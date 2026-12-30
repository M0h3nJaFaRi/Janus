using Common.Domain.Events;

namespace Janus.Domain.Models.Core.Aggregate.CustomFields.Events;

/// <summary>
/// Raised when a custom field value is cleared (soft-deleted).
/// </summary>
public sealed record LedgerCustomFieldValueDeletedEvent(
    Guid LedgerId,
    Guid ValueId,
    DateTimeOffset OccurredAtUtc)
    : DomainEvent(OccurredAtUtc);