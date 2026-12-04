namespace Janus.Domain.Models.Core.Services;

/// <summary>Simple ACT/365 deposit interest math (AST-06).</summary>
public static class DepositInterestAccrualCalculator
{
    /// <summary>Interest for a civil-day span at a nominal annual rate.</summary>
    public static decimal Compute(
        decimal principal,
        decimal annualNominalRate,
        DateOnly periodStartOn,
        DateOnly periodEndOn)
    {
        if (principal < 0m)
            throw new ArgumentOutOfRangeException(nameof(principal));

        if (annualNominalRate < 0m)
            throw new ArgumentOutOfRangeException(nameof(annualNominalRate));

        if (periodEndOn < periodStartOn)
            throw new ArgumentException("Period end must be on or after start.");

        var days = periodEndOn.DayNumber - periodStartOn.DayNumber + 1;
        if (days <= 0 || principal == 0m || annualNominalRate == 0m)
            return 0m;

        const int daysInYear = 365;
        var raw = principal * annualNominalRate * days / daysInYear;
        return decimal.Round(raw, 8, MidpointRounding.ToEven);
    }
}