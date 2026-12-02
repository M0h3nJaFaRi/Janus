namespace Janus.Scheduler.Configuration;

/// <summary>
/// Quartz host options (ADR 0007 P6). ADO job store when persistent store is enabled.
/// </summary>
public sealed class QuartzSchedulerOptions
{
    public const string SectionName = "Scheduler:Quartz";

    /// <summary>
    /// Use MySQL ADO job store when true; otherwise in-memory RAM store (dev/tests).
    /// </summary>
    public bool UsePersistentStore { get; init; }
}