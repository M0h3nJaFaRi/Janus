using Common.Domain.Events;

namespace Janus.Domain.Models.Core.Aggregate.CustomFields.Events;

/// <summary>
/// Raised when a custom field definition is soft-deleted.
/// </summary>
public sealed record LedgerCustomFieldDefinitionDeletedEvent(
    Guid LedgerId,
    Guid DefinitionId,
    DateTimeOffset OccurredAtUtc)
    : DomainEvent(OccurredAtUtc);