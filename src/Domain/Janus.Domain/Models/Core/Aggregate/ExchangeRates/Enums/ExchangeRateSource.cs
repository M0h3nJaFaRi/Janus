using System.ComponentModel;

namespace Janus.Domain.Models.Core.Aggregate.ExchangeRates.Enums;

/// <summary>
/// Origin of an exchange rate snapshot (LED-07).
/// </summary>
public enum ExchangeRateSource : byte
{
    /// <summary>
    /// Entered manually by a ledger member.
    /// </summary>
    [Description("دستی")]
    Manual = 0,

    /// <summary>
    /// Fetched from an external provider (ACL).
    /// </summary>
    [Description("سرویس نرخ")]
    Api = 1,

    /// <summary>
    /// Imported from file or migration seed.
    /// </summary>
    [Description("ورود داده")]
    Import = 2,
}