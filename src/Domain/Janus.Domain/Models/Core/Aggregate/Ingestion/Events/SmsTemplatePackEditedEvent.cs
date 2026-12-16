using Common.Domain.Events;

namespace Janus.Domain.Models.Core.Aggregate.Ingestion.Events;

/// <summary>Raised when pack metadata is updated.</summary>
public sealed record SmsTemplatePackEditedEvent(
    Guid PackId,
    string PackKey,
    string VersionLabel,
    DateTimeOffset OccurredAtUtc) : DomainEvent(OccurredAtUtc);