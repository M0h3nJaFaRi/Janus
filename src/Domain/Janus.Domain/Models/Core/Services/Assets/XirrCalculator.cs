namespace Janus.Domain.Models.Core.Services.Assets;

/// <summary>AST-10 money-weighted annual return (XIRR) with Newton iteration and bracketing fallback.</summary>
public static class XirrCalculator
{
    public const decimal DefaultRateTolerance = 0.0000001m;
    public const int MaxIterations = 100;

    public sealed record CashFlow(DateOnly Date, decimal Amount);

    public enum SolveStatus
    {
        Converged = 0,
        NoSignChange = 1,
        NoSolutionFound = 2,
        InsufficientFlows = 3,
    }

    public sealed record Result(decimal? AnnualRate, SolveStatus Status, string? Detail);

    /// <summary>
    /// Solves for the annual rate where NPV is zero. Amounts follow Excel convention: purchases negative, proceeds positive.
    /// </summary>
    public static Result Solve(IReadOnlyList<CashFlow> flows, decimal rateTolerance = DefaultRateTolerance)
    {
        ArgumentNullException.ThrowIfNull(flows);
        if (flows.Count < 2)
            return new Result(null, SolveStatus.InsufficientFlows, "At least two dated cash flows are required.");

        var ordered = flows.OrderBy(f => f.Date).ToList();
        var hasPositive = ordered.Any(f => f.Amount > 0m);
        var hasNegative = ordered.Any(f => f.Amount < 0m);
        if (!hasPositive || !hasNegative)
            return new Result(null, SolveStatus.NoSignChange, "Cash flows must include at least one inflow and one outflow.");

        var baseDate = ordered[0].Date;
        var yearFractions = ordered.Select(f => YearFraction(baseDate, f.Date)).ToArray();
        var amounts = ordered.Select(f => f.Amount).ToArray();

        var seed = GuessInitialRate(amounts, yearFractions);
        var newton = TryNewton(amounts, yearFractions, seed, rateTolerance);
        if (newton.Status == SolveStatus.Converged)
            return newton;

        var bracket = TryBracketBisection(amounts, yearFractions, rateTolerance);
        return bracket.Status == SolveStatus.Converged ? bracket : newton.Status != SolveStatus.NoSolutionFound ? newton : bracket;
    }

    internal static decimal Npv(IReadOnlyList<decimal> amounts, IReadOnlyList<double> yearFractions, double rate)
    {
        var sum = 0m;
        for (var i = 0; i < amounts.Count; i++)
        {
            var factor = Math.Pow(1d + rate, yearFractions[i]);
            sum += amounts[i] / (decimal)factor;
        }

        return sum;
    }

    internal static decimal NpvDerivative(IReadOnlyList<decimal> amounts, IReadOnlyList<double> yearFractions, double rate)
    {
        var sum = 0m;
        for (var i = 0; i < amounts.Count; i++)
        {
            if (yearFractions[i] == 0d)
                continue;

            var factor = Math.Pow(1d + rate, yearFractions[i] + 1d);
            sum -= amounts[i] * (decimal)yearFractions[i] / (decimal)factor;
        }

        return sum;
    }

    private static Result TryNewton(decimal[] amounts, double[] yearFractions, double seed, decimal rateTolerance)
    {
        var rate = seed;
        for (var i = 0; i < MaxIterations; i++)
        {
            var npv = Npv(amounts, yearFractions, rate);
            if (Math.Abs(npv) <= rateTolerance)
                return new Result((decimal)rate, SolveStatus.Converged, "Newton");

            var deriv = NpvDerivative(amounts, yearFractions, rate);
            if (deriv == 0m)
                break;

            var next = rate - (double)npv / (double)deriv;
            if (double.IsNaN(next) || double.IsInfinity(next) || next <= -0.999999999)
                break;

            if (Math.Abs(next - rate) < (double)rateTolerance)
                return new Result((decimal)next, SolveStatus.Converged, "Newton");

            rate = next;
        }

        return new Result(null, SolveStatus.NoSolutionFound, "Newton did not converge.");
    }

    private static Result TryBracketBisection(decimal[] amounts, double[] yearFractions, decimal rateTolerance)
    {
        double low = -0.99;
        double high = 10d;
        var fLow = Npv(amounts, yearFractions, low);
        var fHigh = Npv(amounts, yearFractions, high);

        if (fLow == 0m)
            return new Result((decimal)low, SolveStatus.Converged, "Bracket endpoint");
        if (fHigh == 0m)
            return new Result((decimal)high, SolveStatus.Converged, "Bracket endpoint");

        if (fLow * fHigh > 0m)
        {
            for (var attempt = 0; attempt < 8; attempt++)
            {
                high *= 2d;
                fHigh = Npv(amounts, yearFractions, high);
                if (fLow * fHigh <= 0m)
                    break;
            }

            if (fLow * fHigh > 0m)
                return new Result(null, SolveStatus.NoSolutionFound, "Could not bracket a root for bisection.");
        }

        for (var i = 0; i < MaxIterations; i++)
        {
            var mid = (low + high) / 2d;
            var fMid = Npv(amounts, yearFractions, mid);
            if (Math.Abs(fMid) <= rateTolerance || high - low < (double)rateTolerance)
                return new Result((decimal)mid, SolveStatus.Converged, "Bisection");

            if (fLow * fMid <= 0m)
            {
                high = mid;
                fHigh = fMid;
            }
            else
            {
                low = mid;
                fLow = fMid;
            }
        }

        return new Result(null, SolveStatus.NoSolutionFound, "Bisection did not converge.");
    }

    private static double GuessInitialRate(decimal[] amounts, double[] yearFractions)
    {
        decimal total = 0m;
        decimal weighted = 0m;
        for (var i = 0; i < amounts.Length; i++)
        {
            total += amounts[i];
            weighted += amounts[i] * (decimal)yearFractions[i];
        }

        if (total == 0m || weighted == 0m)
            return 0.1;

        var rough = (double)(-total / weighted);
        if (double.IsNaN(rough) || rough <= -0.99)
            return 0.1;

        return rough;
    }

    private static double YearFraction(DateOnly baseDate, DateOnly flowDate)
    {
        var days = flowDate.DayNumber - baseDate.DayNumber;
        return days / 365d;
    }
}