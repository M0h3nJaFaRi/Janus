using Common.Domain.Core;
using Common.Domain.Events;
using Janus.Domain.Models.Core.Abstractions;
using Janus.Domain.Models.Core.Aggregate.PlatformWebhooks.Enums;
using Janus.Domain.Models.Core.Aggregate.PlatformWebhooks.Events;

namespace Janus.Domain.Models.Core.Aggregate.PlatformWebhooks;

/// <summary>Outbound webhook queue row with retry metadata (PLT-05).</summary>
public sealed class WebhookOutboxMessage : AggregateRoot<Guid>, ILedgerScoped
{
    public const int MaxPayloadLength = 8000;
    public const int MaxEventTypeLength = 128;
    public const int MaxLastErrorLength = 512;
    public const int MaxAttempts = 8;

    private WebhookOutboxMessage() { }

    public Guid LedgerId { get; private set; }

    public Guid WebhookSubscriptionId { get; private set; }

    public Guid DeliveryId { get; private set; }

    public string EventType { get; private set; } = null!;

    public string PayloadJson { get; private set; } = null!;

    public WebhookOutboxStatus Status { get; private set; }

    public int AttemptCount { get; private set; }

    public DateTimeOffset? NextAttemptAtUtc { get; private set; }

    public string? LastError { get; private set; }

    public static WebhookOutboxMessage Enqueue(
        Guid id,
        Guid ledgerId,
        Guid webhookSubscriptionId,
        string eventType,
        string payloadJson,
        Guid? deliveryId = null,
        ulong? createdBy = null,
        DateTimeOffset occurredAtUtc = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(eventType);
        ArgumentException.ThrowIfNullOrWhiteSpace(payloadJson);
        var at = DomainEventTiming.Resolve(occurredAtUtc);
        var resolvedDeliveryId = deliveryId ?? id;

        var message = new WebhookOutboxMessage(id, createdBy)
            .SetLedgerId(ledgerId)
            .SetWebhookSubscriptionId(webhookSubscriptionId)
            .SetDeliveryId(resolvedDeliveryId)
            .SetEventType(eventType)
            .SetPayloadJson(payloadJson)
            .SetStatus(WebhookOutboxStatus.Pending)
            .SetAttemptCount(0)
            .SetNextAttemptAtUtc(at);

        message.RaiseDomainEvent(
            new WebhookOutboxMessageCreatedEvent(ledgerId, id, resolvedDeliveryId, webhookSubscriptionId, at));
        return message;
    }

    public void MarkProcessing(DateTimeOffset occurredAtUtc = default)
    {
        if (Status is WebhookOutboxStatus.Sent or WebhookOutboxStatus.DeadLetter)
            throw new InvalidOperationException("Terminal outbox rows cannot be processed.");

        if (Status == WebhookOutboxStatus.Processing)
            return;

        SetStatus(WebhookOutboxStatus.Processing);
        RaiseDomainEvent(new WebhookOutboxMessageEditedEvent(LedgerId, Id, DomainEventTiming.Resolve(occurredAtUtc)));
    }

    public void MarkSent(DateTimeOffset occurredAtUtc = default)
    {
        SetStatus(WebhookOutboxStatus.Sent);
        SetNextAttemptAtUtc(null);
        SetLastError(null);
        RaiseDomainEvent(new WebhookOutboxMessageEditedEvent(LedgerId, Id, DomainEventTiming.Resolve(occurredAtUtc)));
    }

    public void RecordFailure(string error, DateTimeOffset nextAttemptAtUtc, DateTimeOffset occurredAtUtc = default)
    {
        var newAttemptCount = AttemptCount + 1;
        var newStatus = newAttemptCount >= MaxAttempts
            ? WebhookOutboxStatus.DeadLetter
            : WebhookOutboxStatus.Failed;

        SetAttemptCount(newAttemptCount);
        SetLastError(TruncateError(error));
        SetNextAttemptAtUtc(nextAttemptAtUtc);
        SetStatus(newStatus);
        RaiseDomainEvent(new WebhookOutboxMessageEditedEvent(LedgerId, Id, DomainEventTiming.Resolve(occurredAtUtc)));
    }

    internal WebhookOutboxMessage SetLedgerId(Guid ledgerId) { LedgerId = ledgerId; return this; }

    internal WebhookOutboxMessage SetWebhookSubscriptionId(Guid subscriptionId)
    {
        WebhookSubscriptionId = subscriptionId;
        return this;
    }

    internal WebhookOutboxMessage SetDeliveryId(Guid deliveryId) { DeliveryId = deliveryId; return this; }

    internal WebhookOutboxMessage SetEventType(string eventType)
    {
        eventType = eventType.Trim();
        if (eventType.Length > MaxEventTypeLength)
            throw new ArgumentOutOfRangeException(nameof(eventType));
        EventType = eventType;
        return this;
    }

    internal WebhookOutboxMessage SetPayloadJson(string payloadJson)
    {
        if (payloadJson.Length > MaxPayloadLength)
            throw new ArgumentOutOfRangeException(nameof(payloadJson));
        PayloadJson = payloadJson;
        return this;
    }

    internal WebhookOutboxMessage SetStatus(WebhookOutboxStatus status) { Status = status; return this; }

    internal WebhookOutboxMessage SetAttemptCount(int attemptCount) { AttemptCount = attemptCount; return this; }

    internal WebhookOutboxMessage SetNextAttemptAtUtc(DateTimeOffset? next) { NextAttemptAtUtc = next; return this; }

    internal WebhookOutboxMessage SetLastError(string? error) { LastError = error is null ? null : TruncateError(error); return this; }

    private static string TruncateError(string error)
    {
        var trimmed = string.IsNullOrWhiteSpace(error) ? "unknown" : error.Trim();
        return trimmed.Length <= MaxLastErrorLength ? trimmed : trimmed[..MaxLastErrorLength];
    }

    private WebhookOutboxMessage(Guid id, ulong? createdBy) : base(id, createdBy) { }
}