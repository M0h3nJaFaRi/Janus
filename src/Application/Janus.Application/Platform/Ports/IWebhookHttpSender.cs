namespace Janus.Application.Platform.Ports;

/// <summary>ACL port for HMAC-signed HTTP webhook delivery (PLT-05).</summary>
public interface IWebhookHttpSender
{
    /// <summary>POST payload to subscriber; returns null on success or a redacted error.</summary>
    Task<WebhookHttpSendResult> SendAsync(
        Uri targetUrl,
        string signingSecret,
        string eventType,
        string payloadJson,
        Guid deliveryId,
        CancellationToken cancellationToken = default);
}

public sealed record WebhookHttpSendResult(bool Succeeded, int? HttpStatusCode, string? ErrorMessage);