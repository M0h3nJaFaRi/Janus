using Common.Domain.Core;
using Janus.Domain.Models.Core.Abstractions;

namespace Janus.Domain.Models.Core.Aggregate.PlatformWebhooks.Entities;

/// <summary>Append-only delivery attempt log (PLT-05).</summary>
public sealed class WebhookDeliveryLogEntry : Entity<Guid>, ILedgerScoped
{
    public const int MaxErrorLength = 512;

    private WebhookDeliveryLogEntry() { }

    public Guid LedgerId { get; private set; }

    public Guid WebhookOutboxMessageId { get; private set; }

    public Guid DeliveryId { get; private set; }

    public int AttemptNumber { get; private set; }

    public bool Succeeded { get; private set; }

    public int? HttpStatusCode { get; private set; }

    public string? ErrorMessage { get; private set; }

    public static WebhookDeliveryLogEntry Record(
        Guid id,
        Guid ledgerId,
        Guid webhookOutboxMessageId,
        Guid deliveryId,
        int attemptNumber,
        bool succeeded,
        int? httpStatusCode,
        string? errorMessage,
        ulong? createdBy = null)
    {
        return new WebhookDeliveryLogEntry(id, createdBy)
            .SetLedgerId(ledgerId)
            .SetWebhookOutboxMessageId(webhookOutboxMessageId)
            .SetDeliveryId(deliveryId)
            .SetAttemptNumber(attemptNumber)
            .SetSucceeded(succeeded)
            .SetHttpStatusCode(httpStatusCode)
            .SetErrorMessage(errorMessage);
    }

    internal WebhookDeliveryLogEntry SetLedgerId(Guid ledgerId) { LedgerId = ledgerId; return this; }

    internal WebhookDeliveryLogEntry SetWebhookOutboxMessageId(Guid messageId) { WebhookOutboxMessageId = messageId; return this; }

    internal WebhookDeliveryLogEntry SetDeliveryId(Guid deliveryId) { DeliveryId = deliveryId; return this; }

    internal WebhookDeliveryLogEntry SetAttemptNumber(int attemptNumber) { AttemptNumber = attemptNumber; return this; }

    internal WebhookDeliveryLogEntry SetSucceeded(bool succeeded) { Succeeded = succeeded; return this; }

    internal WebhookDeliveryLogEntry SetHttpStatusCode(int? code) { HttpStatusCode = code; return this; }

    internal WebhookDeliveryLogEntry SetErrorMessage(string? error)
    {
        if (error is null)
        {
            ErrorMessage = null;
            return this;
        }

        var trimmed = error.Trim();
        ErrorMessage = trimmed.Length <= MaxErrorLength ? trimmed : trimmed[..MaxErrorLength];
        return this;
    }

    private WebhookDeliveryLogEntry(Guid id, ulong? createdBy) : base(id, createdBy) { }
}