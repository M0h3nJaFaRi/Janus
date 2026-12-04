using Common.Application.Cqrs.Abstractions.Commands.Bus;
using Common.Application.Locking;
using Janus.Application.Contracts.Assets.DepositInterest;
using Janus.Application.Contracts.LedgerRecurring;
using Quartz;

namespace Janus.Scheduler.Jobs;

/// <summary>Accrues due deposit interest and posts journal entries (AST-06).</summary>
[DisallowConcurrentExecution]
public sealed class DepositInterestAccrualJob(
    ICommandBus commandBus,
    IRedisDistributedLock distributedLock,
    ILogger<DepositInterestAccrualJob> logger) : IJob
{
    public const string JobIdentity = "deposit-interest-accrual";
    public const string TriggerIdentity = "deposit-interest-accrual-trigger";
    public const string LockResource = "janus:jobs:deposit-interest-accrual";

    public async Task Execute(IJobExecutionContext context)
    {
        var lockSeconds = context.MergedJobDataMap.TryGetInt("lockSeconds", out var configured) && configured > 0
            ? configured
            : 300;
        var ttl = TimeSpan.FromSeconds(Math.Max(30, lockSeconds));

        await using var handle = await distributedLock.TryAcquireAsync(LockResource, ttl, context.CancellationToken).ConfigureAwait(false);
        if (handle is null)
        {
            logger.LogInformation("Deposit interest accrual skipped; distributed lock not acquired.");
            return;
        }

        var asOf = DateOnly.FromDateTime(context.FireTimeUtc.UtcDateTime);
        var idempotencyId = DeterministicJobIdempotency.ForDepositInterestAccrual(asOf);

        var result = await commandBus.SendAsync(
            new AccrueDueDepositInterestCommand(asOf, idempotencyId),
            context.CancellationToken).ConfigureAwait(false);

        logger.LogInformation(
            "Deposit interest accrual asOf={AsOf} plans={Plans} scheduled={Scheduled} posted={Posted} skipped={Skipped}.",
            asOf,
            result.PlansScanned,
            result.AccrualsScheduled,
            result.AccrualsPosted,
            result.AccrualsSkipped);
    }
}