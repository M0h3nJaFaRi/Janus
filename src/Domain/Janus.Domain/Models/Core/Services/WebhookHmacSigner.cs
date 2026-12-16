using System.Security.Cryptography;
using System.Text;

namespace Janus.Domain.Models.Core.Services;

/// <summary>HMAC-SHA256 signing for outbound webhook payloads (PLT-05).</summary>
public static class WebhookHmacSigner
{
    public static string Sign(string signingSecret, long timestampUnixSeconds, string payload)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(signingSecret);
        ArgumentNullException.ThrowIfNull(payload);

        var message = $"{timestampUnixSeconds}.{payload}";
        var key = Encoding.UTF8.GetBytes(signingSecret);
        var data = Encoding.UTF8.GetBytes(message);
        var hash = HMACSHA256.HashData(key, data);
        return Convert.ToHexString(hash).ToLowerInvariant();
    }
}