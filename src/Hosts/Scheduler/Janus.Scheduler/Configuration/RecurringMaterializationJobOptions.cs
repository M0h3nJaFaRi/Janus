namespace Janus.Scheduler.Configuration;

/// <summary>Options for the recurring transaction materialization job (LED-10).</summary>
public sealed class RecurringMaterializationJobOptions
{
    public const string SectionName = "Scheduler:Jobs:RecurringMaterialization";

    public bool Enabled { get; set; } = true;

    public string CronUtc { get; set; } = "0 15 4 * * ?";

    public int LockSeconds { get; set; } = 300;
}