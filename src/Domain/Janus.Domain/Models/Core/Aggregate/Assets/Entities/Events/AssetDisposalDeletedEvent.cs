using Common.Domain.Events;

namespace Janus.Domain.Models.Core.Aggregate.Assets.Entities.Events;

/// <summary>Raised when an asset disposal is soft-deleted.</summary>
public sealed record AssetDisposalDeletedEvent(
    Guid LedgerId,
    Guid AssetId,
    Guid DisposalId,
    DateTimeOffset OccurredAtUtc) : DomainEvent(OccurredAtUtc);