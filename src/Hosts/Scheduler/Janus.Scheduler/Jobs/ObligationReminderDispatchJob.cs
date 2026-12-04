using Common.Application.Cqrs.Abstractions.Commands.Bus;
using Common.Application.Locking;
using Janus.Application.Contracts.LedgerRecurring;
using Janus.Application.Contracts.Obligations.Reminders;
using Quartz;

namespace Janus.Scheduler.Jobs;

/// <summary>Refreshes reminder triggers and enqueues due rows to the notification outbox (OBL-10).</summary>
[DisallowConcurrentExecution]
public sealed class ObligationReminderDispatchJob(
    ICommandBus commandBus,
    IRedisDistributedLock distributedLock,
    ILogger<ObligationReminderDispatchJob> logger) : IJob
{
    public const string JobIdentity = "obligation-reminder-dispatch";
    public const string TriggerIdentity = "obligation-reminder-dispatch-trigger";
    public const string LockResource = "janus:jobs:obligation-reminder-dispatch";

    public async Task Execute(IJobExecutionContext context)
    {
        var lockSeconds = context.MergedJobDataMap.TryGetInt("lockSeconds", out var configured) && configured > 0
            ? configured
            : 300;
        var batchSize = context.MergedJobDataMap.TryGetInt("batchSize", out var batch) && batch > 0 ? batch : 200;
        var ttl = TimeSpan.FromSeconds(Math.Max(30, lockSeconds));

        await using var handle = await distributedLock.TryAcquireAsync(LockResource, ttl, context.CancellationToken).ConfigureAwait(false);
        if (handle is null)
        {
            logger.LogInformation("Obligation reminder dispatch skipped; distributed lock not acquired.");
            return;
        }

        var asOf = context.FireTimeUtc;
        var asOfDate = DateOnly.FromDateTime(asOf.UtcDateTime);

        var refreshId = DeterministicJobIdempotency.ForReminderRefreshSweep(asOfDate);
        var refresh = await commandBus.SendAsync(
            new RefreshAllObligationReminderTriggersCommand(batchSize, refreshId),
            context.CancellationToken).ConfigureAwait(false);

        var processId = DeterministicJobIdempotency.ForDueReminderProcessing(asOf);
        var processed = await commandBus.SendAsync(
            new ProcessDueObligationReminderTriggersCommand(asOf, batchSize, processId),
            context.CancellationToken).ConfigureAwait(false);

        logger.LogInformation(
            "Obligation reminders refresh created={Created} superseded={Superseded}; due processed={Processed} outbox={Outbox}.",
            refresh.TriggersCreated,
            refresh.TriggersSuperseded,
            processed.TriggersProcessed,
            processed.OutboxEnqueued);
    }
}