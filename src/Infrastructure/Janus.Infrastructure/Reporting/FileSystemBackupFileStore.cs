using Janus.Application.Reporting.Ports;
using Janus.Infrastructure.Reporting.Configuration;
using Microsoft.Extensions.Options;

namespace Janus.Infrastructure.Reporting;

internal sealed class FileSystemBackupFileStore(IOptions<LedgerBackupOptions> options) : IBackupFileStore
{
    public async Task<string> WriteEncryptedBackupAsync(Guid ledgerId, byte[] encryptedContent, CancellationToken cancellationToken)
    {
        var directory = options.Value.OutputDirectory;
        Directory.CreateDirectory(directory);
        var fileName = $"ledger-{ledgerId:N}-{DateTimeOffset.UtcNow:yyyyMMddHHmmss}.janus";
        var fullPath = Path.Combine(directory, fileName);
        await File.WriteAllBytesAsync(fullPath, encryptedContent, cancellationToken).ConfigureAwait(false);
        return fullPath;
    }
}