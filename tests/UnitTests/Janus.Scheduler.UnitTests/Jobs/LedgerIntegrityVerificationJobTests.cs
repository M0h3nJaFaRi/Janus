using Common.Application.Cqrs.Abstractions.Queries;
using Common.Application.Cqrs.Abstractions.Queries.Bus;
using Janus.Application.Contracts.Ledgers.Integrity;
using Janus.Scheduler.Jobs;
using Microsoft.Extensions.Logging.Abstractions;
using Quartz;

namespace Janus.Scheduler.UnitTests.Jobs;

public sealed class LedgerIntegrityVerificationJobTests
{
    [Fact]
    public async Task Execute_dispatches_integrity_query()
    {
        var ledgerId = Guid.NewGuid();
        var entryId = Guid.NewGuid();
        var bus = new RecordingQueryBus(new LedgerIntegrityCheckResult(
            1,
            1,
            [new LedgerIntegrityViolation(ledgerId, entryId, "UnbalancedAmount", "sum mismatch")]));

        var job = new LedgerIntegrityVerificationJob(bus, NullLogger<LedgerIntegrityVerificationJob>.Instance);
        var context = new SimpleJobExecutionContext();

        await job.Execute(context);

        Assert.True(bus.WasCalled);
    }

    private sealed class RecordingQueryBus(LedgerIntegrityCheckResult result) : IQueryBus
    {
        public bool WasCalled { get; private set; }

        public Task<TResponse> SendAsync<TResponse>(IQuery<TResponse> query, CancellationToken cancellationToken = default)
        {
            WasCalled = true;
            Assert.IsType<RunLedgerIntegrityCheckQuery>(query);

            if (result is TResponse typed)
                return Task.FromResult(typed);

            throw new InvalidOperationException("Unexpected response type.");
        }
    }

    private sealed class SimpleJobExecutionContext : IJobExecutionContext
    {
        public IScheduler Scheduler => throw new NotImplementedException();

        public ITrigger Trigger => throw new NotImplementedException();

        public ICalendar? Calendar => null;

        public bool Recovering => false;

        public TriggerKey RecoveringTriggerKey => throw new NotImplementedException();

        public int RefireCount => 0;

        public JobDataMap MergedJobDataMap { get; } = new();

        public JobDataMap JobDetailJobDataMap => new();

        public JobDataMap TriggerJobDataMap => new();

        public string FireInstanceId { get; } = Guid.NewGuid().ToString();

        public DateTimeOffset FireTimeUtc => DateTimeOffset.UtcNow;

        public DateTimeOffset? ScheduledFireTimeUtc => FireTimeUtc;

        public DateTimeOffset? PreviousFireTimeUtc => null;

        public DateTimeOffset? NextFireTimeUtc => null;

        public object? Result { get; set; }

        public TimeSpan JobRunTime => TimeSpan.Zero;

        public CancellationToken CancellationToken => CancellationToken.None;

        public IJobDetail JobDetail => JobBuilder.Create<LedgerIntegrityVerificationJob>().Build();

        public IJob JobInstance => throw new NotImplementedException();

        public void Put(object key, object? value) => MergedJobDataMap.Put(key.ToString()!, value);

        public object? Get(object key) => MergedJobDataMap.Get(key.ToString()!);
    }
}