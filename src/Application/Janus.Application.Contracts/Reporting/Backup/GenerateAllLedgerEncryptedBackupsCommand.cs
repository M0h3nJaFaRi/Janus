using Common.Application.Authorization.Abstraction;
using Common.Application.Cqrs.Abstractions.Commands;

namespace Janus.Application.Contracts.Reporting.Backup;

/// <summary>PLT-04 scheduler scope — encrypted backups for every ledger.</summary>
public sealed record GenerateAllLedgerEncryptedBackupsCommand(Guid IdempotencyId) : IIdempotentCommand<LedgerEncryptedBackupRunDto>, IAllowAnonymous;