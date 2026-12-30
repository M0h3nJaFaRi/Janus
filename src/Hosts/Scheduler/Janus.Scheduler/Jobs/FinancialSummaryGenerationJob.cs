using Common.Application.Cqrs.Abstractions.Commands.Bus;
using Common.Application.Locking;
using Janus.Application.Contracts.LedgerRecurring;
using Janus.Application.Contracts.Reporting;
using Quartz;

namespace Janus.Scheduler.Jobs;

/// <summary>Generates idempotent weekly/monthly financial summaries (RPT-11).</summary>
[DisallowConcurrentExecution]
public sealed class FinancialSummaryGenerationJob(
    ICommandBus commandBus,
    IRedisDistributedLock distributedLock,
    ILogger<FinancialSummaryGenerationJob> logger) : IJob
{
    public const string JobIdentity = "financial-summary-generation";
    public const string TriggerIdentity = "financial-summary-generation-trigger";
    public const string LockResource = "janus:jobs:financial-summary-generation";

    public async Task Execute(IJobExecutionContext context)
    {
        var lockSeconds = context.MergedJobDataMap.TryGetInt("lockSeconds", out var configured) && configured > 0
            ? configured
            : 300;
        var ttl = TimeSpan.FromSeconds(Math.Max(30, lockSeconds));

        await using var handle = await distributedLock.TryAcquireAsync(LockResource, ttl, context.CancellationToken).ConfigureAwait(false);
        if (handle is null)
        {
            logger.LogInformation("Financial summary generation skipped; distributed lock not acquired.");
            return;
        }

        var asOf = DateOnly.FromDateTime(context.FireTimeUtc.UtcDateTime);
        var idempotencyId = DeterministicJobIdempotency.ForFinancialSummaryGeneration(asOf);

        var result = await commandBus.SendAsync(
            new GenerateDueFinancialSummariesCommand(asOf, idempotencyId),
            context.CancellationToken).ConfigureAwait(false);

        logger.LogInformation(
            "Financial summary generation asOf={AsOf} ledgers={Ledgers} created={Created} skipped={Skipped}.",
            asOf,
            result.LedgersScanned,
            result.SummariesCreated,
            result.Skipped);
    }
}