namespace Janus.Scheduler.Configuration;

/// <summary>Quartz options for notification outbox dispatch (PLT-07).</summary>
public sealed class NotificationOutboxJobOptions
{
    public const string SectionName = "Scheduler:NotificationOutbox";

    public bool Enabled { get; init; } = true;

    public string CronUtc { get; init; } = "30 */5 * * * ?";

    public int LockSeconds { get; init; } = 300;

    public int BatchSize { get; init; } = 100;
}