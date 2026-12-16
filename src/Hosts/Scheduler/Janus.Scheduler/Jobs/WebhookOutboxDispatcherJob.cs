using Common.Application.Cqrs.Abstractions.Commands.Bus;
using Common.Application.Locking;
using Janus.Application.Contracts.LedgerRecurring;
using Janus.Application.Contracts.Platform.Webhooks;
using Quartz;

namespace Janus.Scheduler.Jobs;

/// <summary>Dispatches pending webhook outbox rows with retries (PLT-05).</summary>
[DisallowConcurrentExecution]
public sealed class WebhookOutboxDispatcherJob(
    ICommandBus commandBus,
    IRedisDistributedLock distributedLock,
    ILogger<WebhookOutboxDispatcherJob> logger) : IJob
{
    public const string JobIdentity = "webhook-outbox-dispatch";
    public const string TriggerIdentity = "webhook-outbox-dispatch-trigger";
    public const string LockResource = "janus:jobs:webhook-outbox-dispatch";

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
            logger.LogInformation("Webhook outbox dispatch skipped; distributed lock not acquired.");
            return;
        }

        var asOf = context.FireTimeUtc;
        var idempotencyId = DeterministicJobIdempotency.ForWebhookOutboxDispatch(asOf);
        var result = await commandBus.SendAsync(
            new DispatchWebhookOutboxCommand(asOf, batchSize, idempotencyId),
            context.CancellationToken).ConfigureAwait(false);

        logger.LogInformation(
            "Webhook outbox dispatch attempted={Attempted} sent={Sent} failed={Failed}.",
            result.Attempted,
            result.Sent,
            result.Failed);
    }
}