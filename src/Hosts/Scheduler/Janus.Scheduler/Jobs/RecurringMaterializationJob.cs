using Common.Application.Cqrs.Abstractions.Commands.Bus;
using Common.Application.Locking;
using Janus.Application.Contracts.LedgerRecurring;
using Quartz;

namespace Janus.Scheduler.Jobs;

/// <summary>Materializes due recurring ledger transactions (LED-10).</summary>
[DisallowConcurrentExecution]
public sealed class RecurringMaterializationJob(
    ICommandBus commandBus,
    IRedisDistributedLock distributedLock,
    ILogger<RecurringMaterializationJob> logger) : IJob
{
    public const string JobIdentity = "recurring-materialization";
    public const string TriggerIdentity = "recurring-materialization-trigger";
    public const string LockResource = "janus:jobs:recurring-materialization";

    public async Task Execute(IJobExecutionContext context)
    {
        var lockSeconds = context.MergedJobDataMap.TryGetInt("lockSeconds", out var configured) && configured > 0
            ? configured
            : 300;
        var ttl = TimeSpan.FromSeconds(Math.Max(30, lockSeconds));

        await using var handle = await distributedLock.TryAcquireAsync(LockResource, ttl, context.CancellationToken).ConfigureAwait(false);
        if (handle is null)
        {
            logger.LogInformation("Recurring materialization skipped; distributed lock not acquired.");
            return;
        }

        var asOf = DateOnly.FromDateTime(context.FireTimeUtc.UtcDateTime);
        var idempotencyId = DeterministicJobIdempotency.ForRecurringMaterialization(asOf);

        var result = await commandBus.SendAsync(
            new MaterializeDueRecurringTransactionsCommand(asOf, idempotencyId),
            context.CancellationToken).ConfigureAwait(false);

        logger.LogInformation(
            "Recurring materialization asOf={AsOf} rules={Rules} scheduled={Scheduled} posted={Posted} skipped={Skipped}.",
            asOf,
            result.RulesScanned,
            result.OccurrencesScheduled,
            result.OccurrencesPosted,
            result.OccurrencesSkipped);
    }
}