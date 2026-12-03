namespace Janus.Application.Reporting.Ports;

/// <summary>Encrypts ledger export payloads (PLT-04).</summary>
public interface ILedgerBackupEncryptor
{
    byte[] Encrypt(ReadOnlySpan<byte> plainContent);
}