using Janus.Domain.Models.Core.Aggregate.BudgetPeriods.Enums;
using Janus.Domain.Models.Core.Services;

namespace Janus.Domain.UnitTests.Services;

public sealed class BudgetPeriodRolloverCopyTests
{
    [Fact]
    public void ComputeNextRolloverCarryIn_applies_policy_on_remaining()
    {
        var carry = BudgetPeriodRolloverCopy.ComputeNextRolloverCarryIn(
            plannedAmount: 1_000_000m,
            rolloverCarryIn: 0m,
            activityAmount: 850_000m,
            BudgetRolloverPolicy.CarryPositive);

        Assert.Equal(150_000m, carry);
    }
}