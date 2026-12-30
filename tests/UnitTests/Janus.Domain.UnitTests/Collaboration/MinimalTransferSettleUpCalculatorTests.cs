using Janus.Domain.Models.Core.Services;

namespace Janus.Domain.UnitTests.Collaboration;

public sealed class MinimalTransferSettleUpCalculatorTests
{
    [Fact]
    public void Compute_never_exceeds_participants_minus_one_transfers()
    {
        var a = Guid.CreateVersion7();
        var b = Guid.CreateVersion7();
        var c = Guid.CreateVersion7();
        var d = Guid.CreateVersion7();

        var nets = new List<ExpenseShareNetBalanceCalculator.NetPosition>
        {
            new(a, 50m),
            new(b, 30m),
            new(c, -40m),
            new(d, -40m),
        };

        var transfers = MinimalTransferSettleUpCalculator.Compute(nets);

        Assert.True(transfers.Count <= nets.Count(n => n.NetAmount != 0) - 1);
        Assert.Equal(80m, transfers.Sum(t => t.Amount));
    }

    [Fact]
    public void Compute_simple_two_party_transfer()
    {
        var payer = Guid.CreateVersion7();
        var debtor = Guid.CreateVersion7();
        var nets = new List<ExpenseShareNetBalanceCalculator.NetPosition>
        {
            new(payer, 100m),
            new(debtor, -100m),
        };

        var transfers = MinimalTransferSettleUpCalculator.Compute(nets);

        Assert.Single(transfers);
        Assert.Equal(debtor, transfers[0].FromCounterpartyId);
        Assert.Equal(payer, transfers[0].ToCounterpartyId);
        Assert.Equal(100m, transfers[0].Amount);
    }
}