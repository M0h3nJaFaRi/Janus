namespace Janus.Scheduler.Configuration;

public sealed class LedgerEncryptedBackupJobOptions
{
    public const string SectionName = "Janus:Jobs:LedgerEncryptedBackup";

    public bool Enabled { get; set; }

    public string CronUtc { get; set; } = "0 0 3 * * ?";
}