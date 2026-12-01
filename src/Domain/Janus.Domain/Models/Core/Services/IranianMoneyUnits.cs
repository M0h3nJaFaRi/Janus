namespace Janus.Domain.Models.Core.Services;

/// <summary>
/// Rial/toman display-unit conversion for LED-09. Ledger storage remains rial-denominated (ADR 0001).
/// </summary>
public static class IranianMoneyUnits
{
    /// <summary>
    /// Number of rials in one toman.
    /// </summary>
    public const int RialsPerToman = 10;

    /// <summary>
    /// Converts a stored rial amount to whole tomans (truncates sub-toman fraction).
    /// </summary>
    public static decimal RialsToTomans(decimal rials) => rials / RialsPerToman;

    /// <summary>
    /// Converts a toman amount to rials for ledger math.
    /// </summary>
    public static decimal TomansToRials(decimal tomans) => tomans * RialsPerToman;
}