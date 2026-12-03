using Common.Application.Authorization.Abstraction;
using Common.Application.Authorization.Contracts;
using Common.Application.Cqrs.Abstractions.Commands.Handler;
using Janus.Application.Contracts.Reporting.Backup;
using Janus.Application.Contracts.Reporting.Export;
using Janus.Application.Ledgers;
using Janus.Application.Reporting.Ports;
using Janus.Domain.Models.Core.Aggregate.Ledgers.Enums;
using Janus.Domain.Models.Core.Aggregate.Ledgers.Repository;
using System.Text.Json;

namespace Janus.Application.Reporting;

internal sealed class GenerateLedgerEncryptedBackupAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<GenerateLedgerEncryptedBackupCommand>
{
    public Task<AuthorizationResult> AuthorizeAsync(GenerateLedgerEncryptedBackupCommand request, CancellationToken cancellationToken) =>
        LedgerMembership.RequireRoleAsync(
            currentUser, members, request.LedgerId, cancellationToken,
            LedgerMemberRole.Owner, LedgerMemberRole.Editor);
}

internal sealed class GenerateLedgerEncryptedBackupCommandHandler(
    LedgerFullExportComposer composer,
    ILedgerBackupEncryptor encryption)
    : ICommandHandler<GenerateLedgerEncryptedBackupCommand, EncryptedLedgerBackupDto>
{
    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = false };

    public async Task<EncryptedLedgerBackupDto> HandleAsync(
        GenerateLedgerEncryptedBackupCommand request,
        CancellationToken cancellationToken)
    {
        var payload = await composer.ComposeAsync(request.LedgerId, cancellationToken).ConfigureAwait(false);
        var plainBytes = JsonSerializer.SerializeToUtf8Bytes(payload, JsonOptions);
        var encrypted = encryption.Encrypt(plainBytes);

        return new EncryptedLedgerBackupDto(
            request.LedgerId,
            $"ledger-{request.LedgerId:N}-backup-{payload.ExportedAtUtc:yyyyMMddHHmmss}.janus",
            "application/octet-stream",
            encrypted);
    }
}

internal sealed class GenerateAllLedgerEncryptedBackupsCommandHandler(
    LedgerFullExportComposer composer,
    ILedgerIdEnumerator ledgerIds,
    IBackupFileStore backupStore,
    ILedgerBackupEncryptor encryption)
    : ICommandHandler<GenerateAllLedgerEncryptedBackupsCommand, LedgerEncryptedBackupRunDto>
{
    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = false };

    public async Task<LedgerEncryptedBackupRunDto> HandleAsync(
        GenerateAllLedgerEncryptedBackupsCommand request,
        CancellationToken cancellationToken)
    {
        _ = request;
        var ids = await ledgerIds.ListLedgerIdsAsync(cancellationToken).ConfigureAwait(false);
        var paths = new List<string>();

        foreach (var ledgerId in ids)
        {
            var payload = await composer.ComposeAsync(ledgerId, cancellationToken).ConfigureAwait(false);
            var plainBytes = JsonSerializer.SerializeToUtf8Bytes(payload, JsonOptions);
            var encrypted = encryption.Encrypt(plainBytes);
            var path = await backupStore.WriteEncryptedBackupAsync(ledgerId, encrypted, cancellationToken).ConfigureAwait(false);
            paths.Add(path);
        }

        return new LedgerEncryptedBackupRunDto(ids.Count, paths.Count, paths);
    }
}