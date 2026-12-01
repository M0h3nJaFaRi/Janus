using Janus.Domain.Models.Core.Aggregate.JournalEntries;
using Janus.Domain.Models.Core.Aggregate.JournalEntries.Entities;

namespace Janus.Domain.UnitTests.JournalEntries;

public sealed class JournalEntryBalanceTests
{
    private static readonly DateTimeOffset FixedInstant = new(2025, 6, 1, 12, 0, 0, TimeSpan.Zero);

    [Fact]
    public void EnsurePostedBalance_accepts_two_line_zero_sum()
    {
        var ledgerId = Guid.NewGuid();
        var entryId = Guid.NewGuid();
        var lines = new[]
        {
            JournalLine.Create(Guid.NewGuid(), ledgerId, entryId, Guid.NewGuid(), 100m, "IRR", occurredAtUtc: FixedInstant),
            JournalLine.Create(Guid.NewGuid(), ledgerId, entryId, Guid.NewGuid(), -100m, "IRR", occurredAtUtc: FixedInstant),
        };

        JournalEntryBalance.EnsurePostedBalance(lines);
    }

    [Fact]
    public void EnsurePostedBalance_rejects_single_line()
    {
        var ledgerId = Guid.NewGuid();
        var entryId = Guid.NewGuid();
        var lines = new[]
        {
            JournalLine.Create(Guid.NewGuid(), ledgerId, entryId, Guid.NewGuid(), 50m, "IRR", occurredAtUtc: FixedInstant),
        };

        Assert.Throws<ArgumentException>(() => JournalEntryBalance.EnsurePostedBalance(lines));
    }

    [Fact]
    public void EnsurePostedBalance_rejects_non_zero_sum_same_currency()
    {
        var ledgerId = Guid.NewGuid();
        var entryId = Guid.NewGuid();
        var lines = new[]
        {
            JournalLine.Create(Guid.NewGuid(), ledgerId, entryId, Guid.NewGuid(), 100m, "IRR", occurredAtUtc: FixedInstant),
            JournalLine.Create(Guid.NewGuid(), ledgerId, entryId, Guid.NewGuid(), -90m, "IRR", occurredAtUtc: FixedInstant),
        };

        Assert.Throws<ArgumentException>(() => JournalEntryBalance.EnsurePostedBalance(lines));
    }
}