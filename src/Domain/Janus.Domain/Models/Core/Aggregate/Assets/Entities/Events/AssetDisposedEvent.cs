using Common.Domain.Events;

namespace Janus.Domain.Models.Core.Aggregate.Assets.Entities.Events;

/// <summary>Raised when a FIFO disposal is recorded.</summary>
public sealed record AssetDisposedEvent(
    Guid LedgerId,
    Guid AssetId,
    Guid DisposalId,
    decimal Quantity,
    decimal TotalRealizedGainLoss,
    DateTimeOffset OccurredAtUtc) : DomainEvent(OccurredAtUtc);