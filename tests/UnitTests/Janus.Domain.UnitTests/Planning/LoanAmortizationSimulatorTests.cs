using Janus.Domain.Models.Core.Services.Planning;

namespace Janus.Domain.UnitTests.Planning;

public sealed class LoanAmortizationSimulatorTests
{
    [Fact]
    public void Simulate_zero_rate_even_principal()
    {
        var result = LoanAmortizationSimulator.Simulate(
            new LoanAmortizationSimulator.Input(1_200_000m, 0m, 12, 0m, 0));

        Assert.Equal(100_000m, result.MonthlyPayment);
        Assert.Equal(12, result.MonthsToPayOff);
        Assert.Equal(0m, result.Schedule.Last().Balance);
    }
}