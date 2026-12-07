using Common.Domain.Core;
using Common.Domain.Events;
using Janus.Domain.Models.Core.Abstractions;
using Janus.Domain.Models.Core.Aggregate.PlatformNotifications.Enums;
using Janus.Domain.Models.Core.Aggregate.PlatformNotifications.Events;

namespace Janus.Domain.Models.Core.Aggregate.PlatformNotifications;

/// <summary>Server-side notification outbox row with retry metadata (PLT-07).</summary>
public sealed class NotificationOutboxMessage : AggregateRoot<Guid>, ILedgerScoped
{
    public const int MaxPayloadLength = 4000;
    public const int MaxLastErrorLength = 512;
    public const int MaxAttempts = 8;

    /// <summary>
    /// EF Core materialization only.
    /// </summary>
    private NotificationOutboxMessage()
    {
        TemplateCode = null!;
        PayloadJson = null!;
    }

    private NotificationOutboxMessage(Guid id, ulong? createdBy) : base(id, createdBy)
    {
        TemplateCode = null!;
        PayloadJson = null!;
    }

    /// <inheritdoc />
    public Guid LedgerId { get; private set; }

    /// <summary>Idempotent delivery identifier (usually same as row id).</summary>
    public Guid DeliveryId { get; private set; }

    /// <summary>Provider channel.</summary>
    public NotificationChannel Channel { get; private set; }

    /// <summary>Template or message kind code.</summary>
    public string TemplateCode { get; private set; }

    /// <summary>Opaque provider payload (no secrets).</summary>
    public string PayloadJson { get; private set; }

    /// <summary>Dispatch status.</summary>
    public NotificationOutboxStatus Status { get; private set; }

    /// <summary>Number of send attempts.</summary>
    public int AttemptCount { get; private set; }

    /// <summary>Next UTC instant when a failed row may be retried.</summary>
    public DateTimeOffset? NextAttemptAtUtc { get; private set; }

    /// <summary>Last provider or infrastructure error (redacted).</summary>
    public string? LastError { get; private set; }

    /// <summary>Enqueues a new outbox message.</summary>
    public static NotificationOutboxMessage Create(
        Guid id,
        Guid ledgerId,
        NotificationChannel channel,
        string templateCode,
        string payloadJson,
        Guid? deliveryId = null,
        ulong? createdBy = null,
        DateTimeOffset occurredAtUtc = default)
    {
        var at = DomainEventTiming.Resolve(occurredAtUtc);
        var resolvedDeliveryId = deliveryId ?? id;

        var message = new NotificationOutboxMessage(id, createdBy)
            .SetLedgerId(ledgerId)
            .SetDeliveryId(resolvedDeliveryId)
            .SetChannel(channel)
            .SetTemplateCode(templateCode)
            .SetPayloadJson(payloadJson)
            .SetStatus(NotificationOutboxStatus.Pending)
            .SetAttemptCount(0)
            .SetNextAttemptAtUtc(at);

        message.RaiseDomainEvent(
            new NotificationOutboxMessageCreatedEvent(ledgerId, id, message.DeliveryId, channel, at));
        return message;
    }

    /// <summary>Enqueues a new outbox message (alias for <see cref="Create"/>).</summary>
    public static NotificationOutboxMessage Enqueue(
        Guid id,
        Guid ledgerId,
        NotificationChannel channel,
        string templateCode,
        string payloadJson,
        Guid? deliveryId = null,
        ulong? createdBy = null,
        DateTimeOffset occurredAtUtc = default) =>
        Create(id, ledgerId, channel, templateCode, payloadJson, deliveryId, createdBy, occurredAtUtc);

    /// <summary>
    /// Applies dispatch metadata from <paramref name="input"/>.
    /// </summary>
    public void Update(NotificationOutboxMessage input, ulong? modifiedBy = null, DateTimeOffset occurredAtUtc = default)
    {
        ArgumentNullException.ThrowIfNull(input);

        if (!HasChanges(input))
            return;

        SetStatus(input.Status);
        SetAttemptCount(input.AttemptCount);
        SetNextAttemptAtUtc(input.NextAttemptAtUtc);
        SetLastError(input.LastError);

        Touch(modifiedBy);
        RaiseDomainEvent(new NotificationOutboxMessageEditedEvent(LedgerId, Id, DomainEventTiming.Resolve(occurredAtUtc)));
    }

    /// <summary>Soft-deletes the outbox row.</summary>
    public void Delete(ulong? deletedBy = null, DateTimeOffset occurredAtUtc = default)
    {
        MarkAsRemoved(deletedBy);
        RaiseDomainEvent(new NotificationOutboxMessageDeletedEvent(LedgerId, Id, DomainEventTiming.Resolve(occurredAtUtc)));
    }

    /// <summary>Marks the row as processing before calling a provider.</summary>
    public void MarkProcessing(DateTimeOffset occurredAtUtc = default)
    {
        if (Status is NotificationOutboxStatus.Sent or NotificationOutboxStatus.DeadLetter)
            throw new InvalidOperationException("Terminal outbox rows cannot be processed.");

        if (Status == NotificationOutboxStatus.Processing)
            return;

        SetStatus(NotificationOutboxStatus.Processing);
        RaiseDomainEvent(new NotificationOutboxMessageEditedEvent(LedgerId, Id, DomainEventTiming.Resolve(occurredAtUtc)));
    }

    /// <summary>Marks successful delivery.</summary>
    public void MarkSent(DateTimeOffset occurredAtUtc = default)
    {
        if (Status == NotificationOutboxStatus.Sent
            && NextAttemptAtUtc is null
            && LastError is null)
        {
            return;
        }

        SetStatus(NotificationOutboxStatus.Sent);
        SetNextAttemptAtUtc(null);
        SetLastError(null);
        RaiseDomainEvent(new NotificationOutboxMessageEditedEvent(LedgerId, Id, DomainEventTiming.Resolve(occurredAtUtc)));
    }

    /// <summary>Records a failed attempt and schedules backoff.</summary>
    public void RecordFailure(string error, DateTimeOffset nextAttemptAtUtc, DateTimeOffset occurredAtUtc = default)
    {
        var newAttemptCount = AttemptCount + 1;
        var newStatus = newAttemptCount >= MaxAttempts
            ? NotificationOutboxStatus.DeadLetter
            : NotificationOutboxStatus.Failed;
        var truncatedError = TruncateError(error);

        if (Status == newStatus
            && AttemptCount == newAttemptCount
            && NextAttemptAtUtc == nextAttemptAtUtc
            && LastError == truncatedError)
        {
            return;
        }

        SetAttemptCount(newAttemptCount);
        SetLastError(truncatedError);
        SetNextAttemptAtUtc(nextAttemptAtUtc);
        SetStatus(newStatus);
        RaiseDomainEvent(new NotificationOutboxMessageEditedEvent(LedgerId, Id, DomainEventTiming.Resolve(occurredAtUtc)));
    }

    /// <summary>Requeues a failed row for manual retry (admin hook).</summary>
    public void RequeueForRetry(DateTimeOffset nextAttemptAtUtc, DateTimeOffset occurredAtUtc = default)
    {
        if (Status is not (NotificationOutboxStatus.Failed or NotificationOutboxStatus.DeadLetter))
            throw new InvalidOperationException("Only failed rows can be requeued.");

        if (Status == NotificationOutboxStatus.Pending && NextAttemptAtUtc == nextAttemptAtUtc)
            return;

        SetStatus(NotificationOutboxStatus.Pending);
        SetNextAttemptAtUtc(nextAttemptAtUtc);
        RaiseDomainEvent(new NotificationOutboxMessageEditedEvent(LedgerId, Id, DomainEventTiming.Resolve(occurredAtUtc)));
    }

    internal NotificationOutboxMessage SetLedgerId(Guid ledgerId)
    {
        LedgerId = ledgerId;
        return this;
    }

    internal NotificationOutboxMessage SetDeliveryId(Guid deliveryId)
    {
        DeliveryId = deliveryId;
        return this;
    }

    internal NotificationOutboxMessage SetChannel(NotificationChannel channel)
    {
        Channel = channel;
        return this;
    }

    internal NotificationOutboxMessage SetTemplateCode(string templateCode)
    {
        if (string.IsNullOrWhiteSpace(templateCode))
            throw new ArgumentException("Template code is required.", nameof(templateCode));

        TemplateCode = templateCode.Trim();
        return this;
    }

    internal NotificationOutboxMessage SetPayloadJson(string payloadJson)
    {
        if (string.IsNullOrWhiteSpace(payloadJson))
            throw new ArgumentException("Payload is required.", nameof(payloadJson));

        if (payloadJson.Length > MaxPayloadLength)
            throw new ArgumentOutOfRangeException(nameof(payloadJson));

        PayloadJson = payloadJson;
        return this;
    }

    internal NotificationOutboxMessage SetStatus(NotificationOutboxStatus status)
    {
        Status = status;
        return this;
    }

    internal NotificationOutboxMessage SetAttemptCount(int attemptCount)
    {
        if (attemptCount < 0)
            throw new ArgumentOutOfRangeException(nameof(attemptCount));

        AttemptCount = attemptCount;
        return this;
    }

    internal NotificationOutboxMessage SetNextAttemptAtUtc(DateTimeOffset? nextAttemptAtUtc)
    {
        NextAttemptAtUtc = nextAttemptAtUtc;
        return this;
    }

    internal NotificationOutboxMessage SetLastError(string? lastError)
    {
        LastError = lastError is null ? null : TruncateError(lastError);
        return this;
    }

    internal bool HasChanges(NotificationOutboxMessage input) =>
        Status != input.Status
        || AttemptCount != input.AttemptCount
        || NextAttemptAtUtc != input.NextAttemptAtUtc
        || LastError != input.LastError;

    private static string TruncateError(string error)
    {
        var trimmed = string.IsNullOrWhiteSpace(error) ? "unknown" : error.Trim();
        return trimmed.Length <= MaxLastErrorLength ? trimmed : trimmed[..MaxLastErrorLength];
    }
}