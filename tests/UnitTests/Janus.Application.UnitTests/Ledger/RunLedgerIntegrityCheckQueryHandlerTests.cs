using Janus.Application.Contracts.Ledgers.Integrity;
using Janus.Application.Ledgers.Integrity;
using Janus.Application.Ledgers.Ports;
using Janus.Domain.Models.Core.Aggregate.JournalEntries.Entities;

namespace Janus.Application.UnitTests.Ledger;

public sealed class RunLedgerIntegrityCheckQueryHandlerTests
{
    private static readonly DateTimeOffset FixedInstant = new(2025, 6, 1, 12, 0, 0, TimeSpan.Zero);

    [Fact]
    public async Task HandleAsync_reports_unbalanced_posted_entry()
    {
        var ledgerId = Guid.NewGuid();
        var balancedEntryId = Guid.NewGuid();
        var brokenEntryId = Guid.NewGuid();

        var snapshots = new List<PostedJournalEntrySnapshot>
        {
            new(
                balancedEntryId,
                ledgerId,
                [
                    JournalLine.Create(Guid.NewGuid(), ledgerId, balancedEntryId, 1ul, 50m, "IRR", occurredAtUtc: FixedInstant),
                    JournalLine.Create(Guid.NewGuid(), ledgerId, balancedEntryId, 2ul, -50m, "IRR", occurredAtUtc: FixedInstant),
                ]),
            new(
                brokenEntryId,
                ledgerId,
                [
                    JournalLine.Create(Guid.NewGuid(), ledgerId, brokenEntryId, 1ul, 40m, "IRR", occurredAtUtc: FixedInstant),
                    JournalLine.Create(Guid.NewGuid(), ledgerId, brokenEntryId, 2ul, -30m, "IRR", occurredAtUtc: FixedInstant),
                ]),
        };

        var handler = new RunLedgerIntegrityCheckQueryHandler(new FakePostedJournalEntryReader(snapshots));

        var result = await handler.HandleAsync(new RunLedgerIntegrityCheckQuery(), CancellationToken.None);

        Assert.Equal(2, result.PostedEntryCount);
        Assert.Equal(1, result.ViolationCount);
        Assert.Single(result.Violations);
        Assert.Equal(brokenEntryId, result.Violations[0].JournalEntryId);
        Assert.Equal("UnbalancedAmount", result.Violations[0].ViolationCode);
    }

    [Fact]
    public async Task HandleAsync_passes_when_all_entries_balance()
    {
        var ledgerId = Guid.NewGuid();
        var entryId = Guid.NewGuid();
        var snapshots = new List<PostedJournalEntrySnapshot>
        {
            new(
                entryId,
                ledgerId,
                [
                    JournalLine.Create(Guid.NewGuid(), ledgerId, entryId, 1ul, 10m, "IRR", occurredAtUtc: FixedInstant),
                    JournalLine.Create(Guid.NewGuid(), ledgerId, entryId, 2ul, -10m, "IRR", occurredAtUtc: FixedInstant),
                ]),
        };

        var handler = new RunLedgerIntegrityCheckQueryHandler(new FakePostedJournalEntryReader(snapshots));

        var result = await handler.HandleAsync(new RunLedgerIntegrityCheckQuery(), CancellationToken.None);

        Assert.Equal(1, result.PostedEntryCount);
        Assert.Equal(0, result.ViolationCount);
        Assert.Empty(result.Violations);
    }

    private sealed class FakePostedJournalEntryReader(IReadOnlyList<PostedJournalEntrySnapshot> snapshots) : IPostedJournalEntryReader
    {
        public Task<IReadOnlyList<PostedJournalEntrySnapshot>> LoadPostedEntriesWithLinesAsync(CancellationToken cancellationToken) =>
            Task.FromResult(snapshots);
    }
}