using Common.Domain.Events;
using Janus.Domain.Models.Core.Aggregate.Assets.Enums;

namespace Janus.Domain.Models.Core.Aggregate.Assets.Events;

/// <summary>Raised when an asset register row is created.</summary>
public sealed record AssetCreatedEvent(
    Guid LedgerId,
    Guid AssetId,
    AssetKind Kind,
    DateTimeOffset OccurredAtUtc) : DomainEvent(OccurredAtUtc);