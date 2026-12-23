using Janus.Domain.Models.Core.Aggregate.LedgerTransactions;
using Janus.Domain.Models.Core.Services;
using Xunit;

namespace Janus.Domain.UnitTests.Platform;

public sealed class SyncEntityTypesTests
{
    [Fact]
    public void Ledger_transaction_maps_to_stable_name()
    {
        Assert.Equal("ledger_transaction", SyncEntityTypes.For(typeof(LedgerTransaction)));
        Assert.True(SyncEntityTypes.IsTracked(typeof(LedgerTransaction)));
    }
}