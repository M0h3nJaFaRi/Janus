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

    private NotificationOutboxMessage() { }

    /// <inheritdoc />
    public Guid LedgerId { get; private set; }

    /// <summary>Idempotent delivery identifier (usually same as row id).</summary>
    public Guid DeliveryId { get; private set; }

    /// <summary>Provider channel.</summary>
    public NotificationChannel Channel { get; private set; }

    /// <summary>Template or message kind code.</summary>
    public string TemplateCode { get; private set; } = null!;

    /// <summary>Opaque provider payload (no secrets).</summary>
    public string PayloadJson { get; private set; } = null!;

    /// <summary>Dispatch status.</summary>
    public NotificationOutboxStatus Status { get; private set; }

    /// <summary>Number of send attempts.</summary>
    public int AttemptCount { get; private set; }

    /// <summary>Next UTC instant when a failed row may be retried.</summary>
    public DateTimeOffset? NextAttemptAtUtc { get; private set; }

    /// <summary>Last provider or infrastructure error (redacted).</summary>
    public string? LastError { get; private set; }

    /// <summary>Enqueues a new outbox message.</summary>
    public static NotificationOutboxMessage Enqueue(
        Guid id,
        Guid ledgerId,
        NotificationChannel channel,
        string templateCode,
        string payloadJson,
        Guid? deliveryId = null,
        ulong? createdBy = null,
        DateTimeOffset occurredAtUtc = default)
    {
        if (string.IsNullOrWhiteSpace(templateCode))
            throw new ArgumentException("Template code is required.", nameof(templateCode));

        if (string.IsNullOrWhiteSpace(payloadJson))
            throw new ArgumentException("Payload is required.", nameof(payloadJson));

        if (payloadJson.Length > MaxPayloadLength)
            throw new ArgumentOutOfRangeException(nameof(payloadJson));

        var at = DomainEventTiming.Resolve(occurredAtUtc);
        var message = new NotificationOutboxMessage(id, createdBy)
        {
            LedgerId = ledgerId,
            DeliveryId = deliveryId ?? id,
            Channel = channel,
            TemplateCode = templateCode.Trim(),
            PayloadJson = payloadJson,
            Status = NotificationOutboxStatus.Pending,
            AttemptCount = 0,
            NextAttemptAtUtc = at,
        };

        message.RaiseDomainEvent(new NotificationOutboxMessageCreatedEvent(ledgerId, id, message.DeliveryId, channel, at));
        return message;
    }

    /// <summary>Marks the row as processing before calling a provider.</summary>
    public void MarkProcessing(DateTimeOffset occurredAtUtc = default)
    {
        if (Status is NotificationOutboxStatus.Sent or NotificationOutboxStatus.DeadLetter)
            throw new InvalidOperationException("Terminal outbox rows cannot be processed.");

        Status = NotificationOutboxStatus.Processing;
        RaiseDomainEvent(new NotificationOutboxMessageEditedEvent(LedgerId, Id, DomainEventTiming.Resolve(occurredAtUtc)));
    }

    /// <summary>Marks successful delivery.</summary>
    public void MarkSent(DateTimeOffset occurredAtUtc = default)
    {
        Status = NotificationOutboxStatus.Sent;
        NextAttemptAtUtc = null;
        LastError = null;
        RaiseDomainEvent(new NotificationOutboxMessageEditedEvent(LedgerId, Id, DomainEventTiming.Resolve(occurredAtUtc)));
    }

    /// <summary>Records a failed attempt and schedules backoff.</summary>
    public void RecordFailure(string error, DateTimeOffset nextAttemptAtUtc, DateTimeOffset occurredAtUtc = default)
    {
        AttemptCount++;
        LastError = TruncateError(error);
        NextAttemptAtUtc = nextAttemptAtUtc;
        Status = AttemptCount >= MaxAttempts ? NotificationOutboxStatus.DeadLetter : NotificationOutboxStatus.Failed;
        RaiseDomainEvent(new NotificationOutboxMessageEditedEvent(LedgerId, Id, DomainEventTiming.Resolve(occurredAtUtc)));
    }

    /// <summary>Requeues a failed row for manual retry (admin hook).</summary>
    public void RequeueForRetry(DateTimeOffset nextAttemptAtUtc, DateTimeOffset occurredAtUtc = default)
    {
        if (Status is not (NotificationOutboxStatus.Failed or NotificationOutboxStatus.DeadLetter))
            throw new InvalidOperationException("Only failed rows can be requeued.");

        Status = NotificationOutboxStatus.Pending;
        NextAttemptAtUtc = nextAttemptAtUtc;
        RaiseDomainEvent(new NotificationOutboxMessageEditedEvent(LedgerId, Id, DomainEventTiming.Resolve(occurredAtUtc)));
    }

    private static string TruncateError(string error)
    {
        var trimmed = string.IsNullOrWhiteSpace(error) ? "unknown" : error.Trim();
        return trimmed.Length <= MaxLastErrorLength ? trimmed : trimmed[..MaxLastErrorLength];
    }

    private NotificationOutboxMessage(Guid id, ulong? createdBy) : base(id, createdBy) { }
}