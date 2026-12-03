namespace Janus.Application.Reporting.Ports;

/// <summary>Encrypted backup artifact store (PLT-04).</summary>
public interface IBackupFileStore
{
    Task<string> WriteEncryptedBackupAsync(Guid ledgerId, byte[] encryptedContent, CancellationToken cancellationToken);
}