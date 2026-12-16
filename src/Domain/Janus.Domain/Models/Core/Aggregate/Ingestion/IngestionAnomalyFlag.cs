using Common.Domain.Core;
using Common.Domain.Events;
using Janus.Domain.Models.Core.Abstractions;
using Janus.Domain.Models.Core.Aggregate.Ingestion.Enums;
using Janus.Domain.Models.Core.Aggregate.Ingestion.Events;

namespace Janus.Domain.Models.Core.Aggregate.Ingestion;

/// <summary>Dismissible anomaly or duplicate flag (ING-06).</summary>
public sealed class IngestionAnomalyFlag : AggregateRoot<Guid>, ILedgerScoped
{
    private IngestionAnomalyFlag()
    {
        ReasonJson = null!;
    }

    public Guid LedgerId { get; private set; }

    public AnomalyFlagKind Kind { get; private set; }

    public AnomalyFlagStatus Status { get; private set; }

    public Guid TargetTransactionId { get; private set; }

    public Guid? RelatedTransactionId { get; private set; }

    public Guid? CategoryId { get; private set; }

    public string ReasonJson { get; private set; }

    public DateTimeOffset DetectedAtUtc { get; private set; }

    public static IngestionAnomalyFlag Create(
        Guid id,
        Guid ledgerId,
        AnomalyFlagKind kind,
        Guid targetTransactionId,
        Guid? relatedTransactionId,
        Guid? categoryId,
        string reasonJson,
        DateTimeOffset detectedAtUtc,
        ulong? createdBy = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(reasonJson);

        var flag = new IngestionAnomalyFlag(id, createdBy)
            .SetLedgerId(ledgerId)
            .SetKind(kind)
            .SetStatus(AnomalyFlagStatus.Open)
            .SetTargetTransactionId(targetTransactionId)
            .SetRelatedTransactionId(relatedTransactionId)
            .SetCategoryId(categoryId)
            .SetReasonJson(reasonJson)
            .SetDetectedAtUtc(detectedAtUtc);

        flag.RaiseDomainEvent(new IngestionAnomalyFlagCreatedEvent(ledgerId, id, detectedAtUtc));
        return flag;
    }

    public void Dismiss(ulong? modifiedBy = null, DateTimeOffset occurredAtUtc = default)
    {
        SetStatus(AnomalyFlagStatus.Dismissed);
        Touch(modifiedBy);
        RaiseDomainEvent(new IngestionAnomalyFlagEditedEvent(LedgerId, Id, DomainEventTiming.Resolve(occurredAtUtc)));
    }

    internal IngestionAnomalyFlag SetLedgerId(Guid ledgerId) { LedgerId = ledgerId; return this; }
    internal IngestionAnomalyFlag SetKind(AnomalyFlagKind kind) { Kind = kind; return this; }
    internal IngestionAnomalyFlag SetStatus(AnomalyFlagStatus status) { Status = status; return this; }
    internal IngestionAnomalyFlag SetTargetTransactionId(Guid id) { TargetTransactionId = id; return this; }
    internal IngestionAnomalyFlag SetRelatedTransactionId(Guid? id) { RelatedTransactionId = id; return this; }
    internal IngestionAnomalyFlag SetCategoryId(Guid? id) { CategoryId = id; return this; }
    internal IngestionAnomalyFlag SetReasonJson(string json) { ReasonJson = json.Trim(); return this; }
    internal IngestionAnomalyFlag SetDetectedAtUtc(DateTimeOffset at) { DetectedAtUtc = at; return this; }

    private IngestionAnomalyFlag(Guid id, ulong? createdBy) : base(id, createdBy) { ReasonJson = null!; }
}