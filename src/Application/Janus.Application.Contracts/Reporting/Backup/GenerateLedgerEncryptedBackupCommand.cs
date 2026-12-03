using Common.Application.Cqrs.Abstractions.Commands;

namespace Janus.Application.Contracts.Reporting.Backup;

/// <summary>PLT-04 on-demand encrypted backup for one ledger.</summary>
public sealed record GenerateLedgerEncryptedBackupCommand(
    Guid LedgerId,
    Guid IdempotencyId) : IIdempotentCommand<EncryptedLedgerBackupDto>;