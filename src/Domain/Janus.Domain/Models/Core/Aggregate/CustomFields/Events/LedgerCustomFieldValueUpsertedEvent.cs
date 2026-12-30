using Common.Domain.Events;

namespace Janus.Domain.Models.Core.Aggregate.CustomFields.Events;

/// <summary>
/// Raised when a custom field value is created or updated.
/// </summary>
public sealed record LedgerCustomFieldValueUpsertedEvent(
    Guid LedgerId,
    Guid ValueId,
    DateTimeOffset OccurredAtUtc)
    : DomainEvent(OccurredAtUtc);