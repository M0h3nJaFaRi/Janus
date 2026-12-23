using Janus.Domain.Models.Core.Services;
using Janus.Domain.Models.Core.ValueObjects;

namespace Janus.Domain.UnitTests.Collaboration;

public sealed class ExpenseShareAllocationCalculatorTests
{
    private const string Irr = "IRR";

    [Fact]
    public void Allocate_equal_shares_sum_to_total()
    {
        var total = Money.Create(100m, Irr);
        var weights = new[]
        {
            new ExpenseShareAllocationCalculator.ShareWeight(Guid.CreateVersion7(), 1, 1),
            new ExpenseShareAllocationCalculator.ShareWeight(Guid.CreateVersion7(), 1, 1),
        };

        var result = ExpenseShareAllocationCalculator.Allocate(total, weights);

        Assert.Equal(100m, result.Sum(r => r.Owed.Amount));
    }

    [Fact]
    public void Allocate_arbitrary_ratios_sum_to_total()
    {
        var total = Money.Create(1_000_000m, Irr);
        var weights = new[]
        {
            new ExpenseShareAllocationCalculator.ShareWeight(Guid.CreateVersion7(), 1, 3),
            new ExpenseShareAllocationCalculator.ShareWeight(Guid.CreateVersion7(), 2, 3),
        };

        var result = ExpenseShareAllocationCalculator.Allocate(total, weights);

        Assert.Equal(1_000_000m, result.Sum(r => r.Owed.Amount));
        Assert.Equal(333_333.3333m, result.First().Owed.Amount, 4);
    }
}