using Janus.Domain.Models.Core.Aggregate.PlatformNotifications.Enums;

namespace Janus.Application.Platform.Ports;

/// <summary>ACL port for push/SMS providers (PLT-07).</summary>
public interface INotificationChannelSender
{
    /// <summary>Attempts delivery; returns null on success or a redacted error message.</summary>
    Task<string?> SendAsync(
        NotificationChannel channel,
        string templateCode,
        string payloadJson,
        Guid deliveryId,
        CancellationToken cancellationToken = default);
}