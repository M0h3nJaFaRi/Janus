using FsCheck;
using FsCheck.Xunit;
using Janus.Domain.Models.Core.Aggregate.JournalEntries;

namespace Janus.Domain.UnitTests.JournalEntries;

public sealed class JournalEntryBalancePropertyTests
{
    private static readonly DateTimeOffset FixedInstant = new(2025, 6, 1, 12, 0, 0, TimeSpan.Zero);
    private static readonly DateOnly FixedDate = new(2025, 6, 1);

    [Property(MaxTest = 200)]
    public Property Posted_balanced_entries_always_sum_to_zero()
    {
        return Prop.ForAll(BalancedLineAmounts(), amounts =>
        {
            var ledgerId = Guid.NewGuid();
            var entryId = Guid.NewGuid();
            var entry = JournalEntry.CreateDraft(entryId, ledgerId, FixedDate, occurredAtUtc: FixedInstant);

            for (var i = 0; i < amounts.Length; i++)
            {
                entry.AddLine(
                    Guid.NewGuid(),
                    (ulong)(i + 1),
                    amounts[i],
                    "IRR",
                    occurredAtUtc: FixedInstant);
            }

            entry.Post(postedAtUtc: FixedInstant);
            return entry.Lines.Sum(l => l.SignedAmount) == 0m;
        });
    }

    [Property(MaxTest = 100)]
    public Property Reversal_preserves_original_and_stays_balanced()
    {
        return Prop.ForAll(BalancedLineAmounts(minLines: 2), amounts =>
        {
            var ledgerId = Guid.NewGuid();
            var entryId = Guid.NewGuid();
            var entry = JournalEntry.CreateDraft(entryId, ledgerId, FixedDate, occurredAtUtc: FixedInstant);

            for (var i = 0; i < amounts.Length; i++)
            {
                entry.AddLine(Guid.NewGuid(), (ulong)(i + 1), amounts[i], "IRR", occurredAtUtc: FixedInstant);
            }

            entry.Post(postedAtUtc: FixedInstant);
            var snapshot = entry.Lines.Select(l => l.SignedAmount).ToArray();

            var reversal = entry.PostReversal(
                Guid.NewGuid(),
                FixedDate,
                _ => Guid.NewGuid(),
                postedAtUtc: FixedInstant);

            var unchanged = entry.Lines.Select(l => l.SignedAmount).SequenceEqual(snapshot);
            var reversalBalanced = reversal.Lines.Sum(l => l.SignedAmount) == 0m;
            var oppositePairs = entry.Lines.Count == reversal.Lines.Count
                && entry.Lines.Zip(reversal.Lines, (a, b) => a.SignedAmount + b.SignedAmount).All(x => x == 0m);

            return unchanged && reversalBalanced && oppositePairs;
        });
    }

    private static Arbitrary<decimal[]> BalancedLineAmounts(int minLines = 2, int maxLines = 6)
    {
        var gen =
            from count in Gen.Choose(minLines, maxLines)
            from raw in Gen.ArrayOf(count - 1, NonZeroDecimal())
            let balancing = -raw.Sum()
            where balancing != 0m
            select raw.Concat([balancing]).ToArray();

        return Arb.From(gen);
    }

    private static Gen<decimal> NonZeroDecimal() =>
        from scale in Gen.Choose(-5, 5)
        from mantissa in Gen.Choose(1, 999_999)
        let amount = mantissa * (decimal)Math.Pow(10, scale)
        where amount != 0m && amount > -1_000_000_000m && amount < 1_000_000_000m
        select amount;
}