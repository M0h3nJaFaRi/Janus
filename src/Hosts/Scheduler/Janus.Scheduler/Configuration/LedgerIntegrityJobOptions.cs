namespace Janus.Scheduler.Configuration;

/// <summary>
/// Schedule and toggles for the ledger integrity verification job.
/// </summary>
public sealed class LedgerIntegrityJobOptions
{
    public const string SectionName = "Scheduler:Jobs:LedgerIntegrity";

    /// <summary>When false, the job is not registered with Quartz.</summary>
    public bool Enabled { get; init; } = true;

    /// <summary>Quartz cron in UTC (default: 03:00 UTC daily).</summary>
    public string CronUtc { get; init; } = "0 0 3 * * ?";
}