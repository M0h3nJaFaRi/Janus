using Janus.Domain.Models.Core.Aggregate.JournalEntries;
using Janus.Domain.Models.Core.Aggregate.JournalEntries.Entities;
using Janus.Domain.Models.Core.Services;

namespace Janus.Domain.UnitTests.JournalEntries;

public sealed class JournalEntryCrossCurrencyBalanceTests
{
    private static readonly DateTimeOffset FixedInstant = new(2025, 6, 1, 12, 0, 0, TimeSpan.Zero);
    private const decimal UsdIrrRate = 42_000m;

    [Fact]
    public void EnsurePostedBalance_accepts_fx_lines_when_functional_amounts_net_zero()
    {
        var ledgerId = Guid.NewGuid();
        var entryId = Guid.NewGuid();

        const decimal usdLeg = -100m;
        const decimal irrLeg = 4_200_000m;

        var functionalUsd = CrossCurrencyConversion.ToFunctionalAmount(
            usdLeg,
            "USD",
            "IRR",
            "USD",
            "IRR",
            UsdIrrRate);
        var functionalIrr = irrLeg;

        var lines = new[]
        {
            JournalLine.Create(
                Guid.NewGuid(),
                ledgerId,
                entryId,
                Guid.NewGuid(),
                usdLeg,
                "USD",
                functionalAmount: functionalUsd,
                exchangeRate: UsdIrrRate,
                occurredAtUtc: FixedInstant),
            JournalLine.Create(
                Guid.NewGuid(),
                ledgerId,
                entryId,
                Guid.NewGuid(),
                irrLeg,
                "IRR",
                functionalAmount: functionalIrr,
                occurredAtUtc: FixedInstant),
        };

        JournalEntryBalance.EnsurePostedBalance(lines);
        Assert.Equal(0m, lines.Sum(l => l.FunctionalAmount!.Value));
    }

    [Fact]
    public void EnsurePostedBalance_rejects_fx_lines_missing_functional_amount()
    {
        var ledgerId = Guid.NewGuid();
        var entryId = Guid.NewGuid();
        var lines = new[]
        {
            JournalLine.Create(Guid.NewGuid(), ledgerId, entryId, Guid.NewGuid(), -100m, "USD", occurredAtUtc: FixedInstant),
            JournalLine.Create(Guid.NewGuid(), ledgerId, entryId, Guid.NewGuid(), 100m, "IRR", occurredAtUtc: FixedInstant),
        };

        Assert.Throws<ArgumentException>(() => JournalEntryBalance.EnsurePostedBalance(lines));
    }
}