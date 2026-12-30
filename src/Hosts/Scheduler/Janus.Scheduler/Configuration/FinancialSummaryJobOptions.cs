namespace Janus.Scheduler.Configuration;

/// <summary>Quartz options for financial summary generation (RPT-11).</summary>
public sealed class FinancialSummaryJobOptions
{
    public const string SectionName = "Scheduler:Jobs:FinancialSummary";

    public bool Enabled { get; init; } = true;

    public string CronUtc { get; init; } = "0 15 4 * * ?";

    public int LockSeconds { get; init; } = 300;
}