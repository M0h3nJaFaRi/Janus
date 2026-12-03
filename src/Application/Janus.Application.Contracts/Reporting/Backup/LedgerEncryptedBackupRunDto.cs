namespace Janus.Application.Contracts.Reporting.Backup;

public sealed record LedgerEncryptedBackupRunDto(
    int LedgerCount,
    int WrittenCount,
    IReadOnlyList<string> OutputPaths);