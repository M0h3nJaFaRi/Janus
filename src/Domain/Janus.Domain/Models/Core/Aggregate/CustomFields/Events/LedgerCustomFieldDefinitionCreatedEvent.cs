using Common.Domain.Events;

namespace Janus.Domain.Models.Core.Aggregate.CustomFields.Events;

/// <summary>
/// Raised when a custom field definition is created.
/// </summary>
public sealed record LedgerCustomFieldDefinitionCreatedEvent(
    Guid LedgerId,
    Guid DefinitionId,
    DateTimeOffset OccurredAtUtc)
    : DomainEvent(OccurredAtUtc);