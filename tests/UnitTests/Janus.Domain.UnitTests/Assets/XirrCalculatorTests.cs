using Janus.Domain.Models.Core.Services.Assets;

namespace Janus.Domain.UnitTests.Assets;

public sealed class XirrCalculatorTests
{
    private const decimal Tol = 0.0001m;

    [Fact]
    public void Solve_reference_spreadsheet_case_within_tolerance()
    {
        var flows = new List<XirrCalculator.CashFlow>
        {
            new(new DateOnly(2008, 1, 1), -10_000m),
            new(new DateOnly(2008, 3, 1), 2_750m),
            new(new DateOnly(2008, 10, 30), 4_250m),
            new(new DateOnly(2009, 2, 15), 3_250m),
            new(new DateOnly(2009, 4, 1), 2_750m),
        };

        var result = XirrCalculator.Solve(flows);
        Assert.Equal(XirrCalculator.SolveStatus.Converged, result.Status);
        Assert.NotNull(result.AnnualRate);

        var expectedPercent = 37.34m;
        var actualPercent = result.AnnualRate!.Value * 100m;
        Assert.InRange(actualPercent, expectedPercent - 0.01m, expectedPercent + 0.01m);
    }

    [Fact]
    public void Solve_no_sign_change_returns_status()
    {
        var flows = new List<XirrCalculator.CashFlow>
        {
            new(new DateOnly(2024, 1, 1), 100m),
            new(new DateOnly(2024, 6, 1), 200m),
        };

        var result = XirrCalculator.Solve(flows);
        Assert.Equal(XirrCalculator.SolveStatus.NoSignChange, result.Status);
        Assert.Null(result.AnnualRate);
    }

    [Fact]
    public void Solve_single_flow_insufficient()
    {
        var flows = new List<XirrCalculator.CashFlow> { new(new DateOnly(2024, 1, 1), -100m) };
        var result = XirrCalculator.Solve(flows);
        Assert.Equal(XirrCalculator.SolveStatus.InsufficientFlows, result.Status);
    }
}