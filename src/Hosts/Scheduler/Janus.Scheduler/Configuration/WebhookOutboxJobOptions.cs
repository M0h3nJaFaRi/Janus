namespace Janus.Scheduler.Configuration;

/// <summary>Quartz options for webhook outbox dispatch (PLT-05).</summary>
public sealed class WebhookOutboxJobOptions
{
    public const string SectionName = "Scheduler:WebhookOutbox";

    public bool Enabled { get; init; } = true;

    public string CronUtc { get; init; } = "0 */5 * * * ?";

    public int LockSeconds { get; init; } = 300;

    public int BatchSize { get; init; } = 100;
}