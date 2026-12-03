using Common.Application.Cqrs.Abstractions.Queries.Bus;
using Janus.Application.Contracts.Ledgers.Integrity;
using Quartz;

namespace Janus.Scheduler.Jobs;

/// <summary>
/// Periodic ledger integrity verification (M0-T7); thin trigger over Application query.
/// </summary>
[DisallowConcurrentExecution]
public sealed class LedgerIntegrityVerificationJob(
    IQueryBus queryBus,
    ILogger<LedgerIntegrityVerificationJob> logger) : IJob
{
    public const string JobIdentity = "ledger-integrity-verification";
    public const string TriggerIdentity = "ledger-integrity-verification-trigger";

    public async Task Execute(IJobExecutionContext context)
    {
        var result = await queryBus.SendAsync(new RunLedgerIntegrityCheckQuery(), context.CancellationToken);

        if (result.ViolationCount == 0)
        {
            logger.LogInformation(
                "Ledger integrity check passed ({PostedEntryCount} posted entries scanned).",
                result.PostedEntryCount);
            return;
        }

        foreach (var violation in result.Violations)
        {
            logger.LogWarning(
                "Ledger integrity violation code={ViolationCode} ledgerId={LedgerId} journalEntryId={JournalEntryId}",
                violation.ViolationCode,
                violation.LedgerId,
                violation.JournalEntryId);
        }

        logger.LogWarning(
            "Ledger integrity check reported {ViolationCount} violation(s) among {PostedEntryCount} posted entries.",
            result.ViolationCount,
            result.PostedEntryCount);
    }
}