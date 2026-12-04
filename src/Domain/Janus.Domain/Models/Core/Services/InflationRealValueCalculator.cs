namespace Janus.Domain.Models.Core.Services;

/// <summary>Deflates nominal amounts using CPI-style index ratios (AST-08).</summary>
public static class InflationRealValueCalculator
{
    /// <summary>
    /// Real value in base-period units: <c>nominal * indexBase / indexAsOf</c>.
    /// Returns <paramref name="nominal"/> when either index is null or non-positive.
    /// </summary>
    public static decimal? ToReal(decimal nominal, decimal? indexAsOf, decimal? indexBase)
    {
        if (indexAsOf is null or <= 0m || indexBase is null or <= 0m)
            return null;

        return nominal * indexBase.Value / indexAsOf.Value;
    }
}