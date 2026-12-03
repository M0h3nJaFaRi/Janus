namespace Janus.Application.Contracts.Reporting.Backup;

public sealed record EncryptedLedgerBackupDto(
    Guid LedgerId,
    string FileName,
    string ContentType,
    byte[] EncryptedContent);