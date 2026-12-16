using Common.Domain.Events;

namespace Janus.Domain.Models.Core.Aggregate.Ingestion.Events;

/// <summary>Raised when a template pack is soft-deleted.</summary>
public sealed record SmsTemplatePackDeletedEvent(
    Guid PackId,
    string PackKey,
    DateTimeOffset OccurredAtUtc) : DomainEvent(OccurredAtUtc);