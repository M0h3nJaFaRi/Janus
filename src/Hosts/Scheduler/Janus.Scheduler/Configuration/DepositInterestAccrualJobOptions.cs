namespace Janus.Scheduler.Configuration;

/// <summary>Options for the deposit interest accrual job (AST-06).</summary>
public sealed class DepositInterestAccrualJobOptions
{
    public const string SectionName = "Scheduler:Jobs:DepositInterestAccrual";

    public bool Enabled { get; set; } = true;

    public string CronUtc { get; set; } = "0 30 4 * * ?";

    public int LockSeconds { get; set; } = 300;
}