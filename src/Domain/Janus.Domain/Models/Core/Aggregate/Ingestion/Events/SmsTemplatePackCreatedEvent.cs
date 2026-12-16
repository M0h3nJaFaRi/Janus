using Common.Domain.Events;

namespace Janus.Domain.Models.Core.Aggregate.Ingestion.Events;

/// <summary>Raised when a platform SMS template pack is published.</summary>
public sealed record SmsTemplatePackCreatedEvent(
    Guid PackId,
    string PackKey,
    string VersionLabel,
    DateTimeOffset OccurredAtUtc) : DomainEvent(OccurredAtUtc);