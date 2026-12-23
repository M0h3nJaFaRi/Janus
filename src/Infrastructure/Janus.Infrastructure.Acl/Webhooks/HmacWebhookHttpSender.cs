using System.Net.Http.Headers;
using System.Text;
using Janus.Application.Platform.Ports;
using Janus.Domain.Models.Core.Services;
using Microsoft.Extensions.Logging;

namespace Janus.Infrastructure.Acl.Webhooks;

/// <summary>HMAC-signed HTTP webhook sender (PLT-05).</summary>
internal sealed class HmacWebhookHttpSender(IHttpClientFactory httpClientFactory, ILogger<HmacWebhookHttpSender> logger)
    : IWebhookHttpSender
{
    public const string DeliveryIdHeader = "X-Janus-Delivery-Id";
    public const string EventTypeHeader = "X-Janus-Event-Type";
    public const string TimestampHeader = "X-Janus-Timestamp";
    public const string SignatureHeader = "X-Janus-Signature";

    public async Task<WebhookHttpSendResult> SendAsync(
        Uri targetUrl,
        string signingSecret,
        string eventType,
        string payloadJson,
        Guid deliveryId,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var client = httpClientFactory.CreateClient(nameof(HmacWebhookHttpSender));
            var timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            var signature = WebhookHmacSigner.Sign(signingSecret, timestamp, payloadJson);

            using var request = new HttpRequestMessage(HttpMethod.Post, targetUrl);
            request.Content = new StringContent(payloadJson, Encoding.UTF8, "application/json");
            request.Headers.Add(DeliveryIdHeader, deliveryId.ToString("D"));
            request.Headers.Add(EventTypeHeader, eventType);
            request.Headers.Add(TimestampHeader, timestamp.ToString());
            request.Headers.Add(SignatureHeader, $"sha256={signature}");
            request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            using var response = await client.SendAsync(request, cancellationToken).ConfigureAwait(false);
            if (response.IsSuccessStatusCode)
                return new WebhookHttpSendResult(true, (int)response.StatusCode, null);

            return new WebhookHttpSendResult(false, (int)response.StatusCode, $"http {(int)response.StatusCode}");
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
            logger.LogWarning(ex, "Webhook delivery failed for {DeliveryId}", deliveryId);
            return new WebhookHttpSendResult(false, null, "transport error");
        }
    }
}