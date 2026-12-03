namespace Janus.Infrastructure.Reporting.Configuration;

public sealed class LedgerBackupOptions
{
    public const string SectionName = "Janus:LedgerBackup";

    public bool Enabled { get; set; }

    public string CronUtc { get; set; } = "0 0 3 * * ?";

    public string OutputDirectory { get; set; } = "backups";
}