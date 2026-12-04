namespace Janus.Scheduler.Configuration;

/// <summary>Quartz options for obligation reminder jobs (OBL-10).</summary>
public sealed class ObligationReminderJobOptions
{
    public const string SectionName = "Scheduler:ObligationReminders";

    public bool Enabled { get; init; } = true;

    public string CronUtc { get; init; } = "0 */5 * * * ?";

    public int LockSeconds { get; init; } = 300;

    public int BatchSize { get; init; } = 200;
}