using Janus.Application.Platform.Ports;
using Janus.Domain.Models.Core.Aggregate.PlatformNotifications.Enums;
using Microsoft.Extensions.Logging;

namespace Janus.Infrastructure.Platform;

/// <summary>Default sender that acknowledges without external providers until ACL adapters are wired (PLT-07).</summary>
internal sealed class LoggingNotificationChannelSender(ILogger<LoggingNotificationChannelSender> logger) : INotificationChannelSender
{
    public Task<string?> SendAsync(
        NotificationChannel channel,
        string templateCode,
        string payloadJson,
        Guid deliveryId,
        CancellationToken cancellationToken = default)
    {
        logger.LogInformation(
            "Notification accepted channel={Channel} template={TemplateCode} deliveryId={DeliveryId}",
            channel,
            templateCode,
            deliveryId);
        return Task.FromResult<string?>(null);
    }
}