using Framework.Security.Encryption;
using Janus.Application.Reporting.Ports;

namespace Janus.Infrastructure.Reporting;

internal sealed class LedgerBackupEncryptor(IAesEncryptionService encryption) : ILedgerBackupEncryptor
{
    public byte[] Encrypt(ReadOnlySpan<byte> plainContent) => encryption.Encrypt(plainContent);
}