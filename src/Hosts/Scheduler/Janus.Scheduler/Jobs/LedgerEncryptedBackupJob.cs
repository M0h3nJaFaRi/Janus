using Common.Application.Cqrs.Abstractions.Commands.Bus;
using Janus.Application.Contracts.Reporting.Backup;
using Quartz;

namespace Janus.Scheduler.Jobs;

/// <summary>PLT-04 scheduled encrypted ledger backups.</summary>
[DisallowConcurrentExecution]
public sealed class LedgerEncryptedBackupJob(
    ICommandBus commandBus,
    ILogger<LedgerEncryptedBackupJob> logger) : IJob
{
    public const string JobIdentity = "ledger-encrypted-backup";
    public const string TriggerIdentity = "ledger-encrypted-backup-trigger";

    public async Task Execute(IJobExecutionContext context)
    {
        var result = await commandBus.SendAsync(
            new GenerateAllLedgerEncryptedBackupsCommand(Guid.NewGuid()),
            context.CancellationToken);

        logger.LogInformation(
            "Encrypted ledger backup job wrote {WrittenCount} file(s) for {LedgerCount} ledger(s).",
            result.WrittenCount,
            result.LedgerCount);
    }
}