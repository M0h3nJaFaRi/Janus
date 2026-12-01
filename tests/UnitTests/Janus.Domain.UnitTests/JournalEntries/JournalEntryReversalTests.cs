using Janus.Domain.Models.Core.Aggregate.JournalEntries;
using Janus.Domain.Models.Core.Aggregate.JournalEntries.Enums;

namespace Janus.Domain.UnitTests.JournalEntries;

public sealed class JournalEntryReversalTests
{
    private static readonly DateTimeOffset FixedInstant = new(2025, 6, 1, 12, 0, 0, TimeSpan.Zero);
    private static readonly DateOnly FixedDate = new(2025, 6, 1);

    [Fact]
    public void PostReversal_does_not_mutate_original_lines()
    {
        var ledgerId = Guid.NewGuid();
        var entryId = Guid.NewGuid();
        var accountA = Guid.NewGuid();
        var accountB = Guid.NewGuid();

        var entry = JournalEntry.CreateDraft(entryId, ledgerId, FixedDate, occurredAtUtc: FixedInstant);
        entry.AddLine(Guid.NewGuid(), accountA, 250m, "IRR", occurredAtUtc: FixedInstant);
        entry.AddLine(Guid.NewGuid(), accountB, -250m, "IRR", occurredAtUtc: FixedInstant);
        entry.Post(postedAtUtc: FixedInstant);

        var before = entry.Lines.Select(l => (l.Id, l.SignedAmount, l.CurrencyCode)).ToArray();

        var reversalId = Guid.NewGuid();
        var lineIds = new[] { Guid.NewGuid(), Guid.NewGuid() };
        var reversal = entry.PostReversal(
            reversalId,
            FixedDate,
            i => lineIds[i],
            postedAtUtc: FixedInstant);

        var after = entry.Lines.Select(l => (l.Id, l.SignedAmount, l.CurrencyCode)).ToArray();
        Assert.Equal(before, after);
        Assert.Equal(JournalEntryStatus.Posted, entry.Status);
        Assert.Equal(JournalEntryStatus.Posted, reversal.Status);
        Assert.Equal(entryId, reversal.ReversesEntryId);
        Assert.Equal(0m, reversal.Lines.Sum(l => l.SignedAmount));
    }

    [Fact]
    public void Posted_entry_cannot_add_lines()
    {
        var entry = JournalEntry.CreateDraft(Guid.NewGuid(), Guid.NewGuid(), FixedDate, occurredAtUtc: FixedInstant);
        entry.AddLine(Guid.NewGuid(), Guid.NewGuid(), 10m, "IRR", occurredAtUtc: FixedInstant);
        entry.AddLine(Guid.NewGuid(), Guid.NewGuid(), -10m, "IRR", occurredAtUtc: FixedInstant);
        entry.Post(postedAtUtc: FixedInstant);

        Assert.Throws<InvalidOperationException>(() =>
            entry.AddLine(Guid.NewGuid(), Guid.NewGuid(), 5m, "IRR", occurredAtUtc: FixedInstant));
    }
}