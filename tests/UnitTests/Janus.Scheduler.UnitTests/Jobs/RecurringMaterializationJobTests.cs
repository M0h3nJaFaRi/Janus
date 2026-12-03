using Common.Application.Cqrs.Abstractions.Commands;
using Common.Application.Cqrs.Abstractions.Commands.Bus;
using Common.Application.Locking;
using Janus.Application.Contracts.LedgerRecurring;
using Janus.Scheduler.Jobs;
using Microsoft.Extensions.Logging.Abstractions;
using Quartz;

namespace Janus.Scheduler.UnitTests.Jobs;

public sealed class RecurringMaterializationJobTests
{
    [Fact]
    public async Task Execute_dispatches_materialize_command_when_lock_acquired()
    {
        var bus = new RecordingCommandBus();
        var job = new RecurringMaterializationJob(bus, new FakeLock(acquired: true), NullLogger<RecurringMaterializationJob>.Instance);
        var context = new SimpleJobExecutionContext();

        await job.Execute(context);

        Assert.True(bus.WasCalled);
    }

    [Fact]
    public async Task Execute_skips_when_lock_not_acquired()
    {
        var bus = new RecordingCommandBus();
        var job = new RecurringMaterializationJob(bus, new FakeLock(acquired: false), NullLogger<RecurringMaterializationJob>.Instance);
        var context = new SimpleJobExecutionContext();

        await job.Execute(context);

        Assert.False(bus.WasCalled);
    }

    private sealed class RecordingCommandBus : ICommandBus
    {
        public bool WasCalled { get; private set; }

        public Task<TResponse> SendAsync<TResponse>(ICommand<TResponse> command, CancellationToken cancellationToken = default)
        {
            WasCalled = true;
            Assert.IsType<MaterializeDueRecurringTransactionsCommand>(command);

            if (new MaterializeDueRecurringTransactionsResultDto(0, 0, 0, 0) is TResponse typed)
                return Task.FromResult(typed);

            throw new InvalidOperationException("Unexpected response type.");
        }

        public Task SendAsync(ICommand command, CancellationToken cancellationToken = default) =>
            throw new NotImplementedException();
    }

    private sealed class FakeLock(bool acquired) : IRedisDistributedLock
    {
        public Task<IRedisDistributedLockHandle?> TryAcquireAsync(string resource, TimeSpan ttl, CancellationToken cancellationToken = default) =>
            Task.FromResult<IRedisDistributedLockHandle?>(acquired ? new Handle() : null);

        private sealed class Handle : IRedisDistributedLockHandle
        {
            public string Resource => RecurringMaterializationJob.LockResource;

            public Task ReleaseAsync(CancellationToken cancellationToken = default) => Task.CompletedTask;

            public ValueTask DisposeAsync() => ValueTask.CompletedTask;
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
        public JobDataMap MergedJobDataMap { get; } = new() { ["lockSeconds"] = 300 };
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
        public IJobDetail JobDetail => JobBuilder.Create<RecurringMaterializationJob>().Build();
        public IJob JobInstance => throw new NotImplementedException();
        public void Put(object key, object? value) => MergedJobDataMap.Put(key.ToString()!, value);
        public object? Get(object key) => MergedJobDataMap.Get(key.ToString()!);
    }
}