using Janus.Domain.Models.Core.Services;
using Xunit;

namespace Janus.Domain.UnitTests.Assets;

public sealed class DepositInterestAccrualCalculatorTests
{
    [Fact]
    public void Full_year_principal_at_ten_percent_is_ten_percent_of_principal()
    {
        var interest = DepositInterestAccrualCalculator.Compute(
            principal: 1_000_000m,
            annualNominalRate: 0.10m,
            periodStartOn: new DateOnly(2026, 1, 1),
            periodEndOn: new DateOnly(2026, 12, 31));

        Assert.Equal(100_000m, interest);
    }

    [Fact]
    public void January_slice_uses_act_over_365()
    {
        var interest = DepositInterestAccrualCalculator.Compute(
            principal: 365_000m,
            annualNominalRate: 0.365m,
            periodStartOn: new DateOnly(2026, 1, 1),
            periodEndOn: new DateOnly(2026, 1, 31));

        Assert.Equal(11_315m, interest);
    }
}