using Common.Domain.Events;

namespace Janus.Domain.Models.Core.Aggregate.CustomFields.Events;

/// <summary>
/// Raised when a custom field definition is updated.
/// </summary>
public sealed record LedgerCustomFieldDefinitionEditedEvent(
    Guid LedgerId,
    Guid DefinitionId,
    DateTimeOffset OccurredAtUtc)
    : DomainEvent(OccurredAtUtc);