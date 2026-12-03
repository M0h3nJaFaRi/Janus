using Janus.Domain.Models.Core.Services;

namespace Janus.Domain.UnitTests.LedgerTransactions;

public sealed class TransactionSplitRulesTests
{
    [Fact]
    public void EnsureSplitsSumToTotal_mismatch_throws()
    {
        Assert.Throws<ArgumentException>(() =>
            TransactionSplitRules.EnsureSplitsSumToTotal(100m, [60m, 30m]));
    }

    [Fact]
    public void EnsureSplitsSumToTotal_matches_ok()
    {
        TransactionSplitRules.EnsureSplitsSumToTotal(100m, [60m, 40m]);
    }
}