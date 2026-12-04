using Common.Application.Cqrs.Abstractions.Commands.Bus;
using Common.Application.Locking;
using Janus.Application.Contracts.LedgerRecurring;
using Janus.Application.Contracts.Platform.Notifications;
using Quartz;

namespace Janus.Scheduler.Jobs;

/// <summary>Dispatches pending notification outbox rows with retries (PLT-07).</summary>
[DisallowConcurrentExecution]
public sealed class NotificationOutboxDispatcherJob(
    ICommandBus commandBus,
    IRedisDistributedLock distributedLock,
    ILogger<NotificationOutboxDispatcherJob> logger) : IJob
{
    public const string JobIdentity = "notification-outbox-dispatch";
    public const string TriggerIdentity = "notification-outbox-dispatch-trigger";
    public const string LockResource = "janus:jobs:notification-outbox-dispatch";

    public async Task Execute(IJobExecutionContext context)
    {
        var lockSeconds = context.MergedJobDataMap.TryGetInt("lockSeconds", out var configured) && configured > 0
            ? configured
            : 300;
        var batchSize = context.MergedJobDataMap.TryGetInt("batchSize", out var batch) && batch > 0 ? batch : 100;
        var ttl = TimeSpan.FromSeconds(Math.Max(30, lockSeconds));

        await using var handle = await distributedLock.TryAcquireAsync(LockResource, ttl, context.CancellationToken).ConfigureAwait(false);
        if (handle is null)
        {
            logger.LogInformation("Notification outbox dispatch skipped; distributed lock not acquired.");
            return;
        }

        var asOf = context.FireTimeUtc;
        var idempotencyId = DeterministicJobIdempotency.ForNotificationOutboxDispatch(asOf);
        var result = await commandBus.SendAsync(
            new DispatchNotificationOutboxCommand(asOf, batchSize, idempotencyId),
            context.CancellationToken).ConfigureAwait(false);

        logger.LogInformation(
            "Notification outbox dispatch attempted={Attempted} sent={Sent} failed={Failed}.",
            result.Attempted,
            result.Sent,
            result.Failed);
    }
}