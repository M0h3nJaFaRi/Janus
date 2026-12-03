using Common.Framework.Helpers.Currency;
using Janus.Application.Contracts.Platform.Currencies;
using Janus.Application.Platform.Ports;

namespace Janus.Infrastructure.Platform;

internal sealed class PlatformCurrencyCatalog : IPlatformCurrencyCatalog
{
    public async Task<IReadOnlyList<PlatformCurrencyDto>> ListAsync(CancellationToken cancellationToken = default)
    {
        var rows = await CurrencyHelper.GetAllCurrenciesAsync(cancellationToken).ConfigureAwait(false);
        return rows
            .Select(c => new PlatformCurrencyDto(
                c.CurrencyCode,
                c.CurrencyName,
                c.Symbol,
                string.Equals(c.CurrencyCode, "IRR", StringComparison.OrdinalIgnoreCase) ? 0 : 2))
            .OrderBy(c => c.CurrencyCode, StringComparer.Ordinal)
            .ToList();
    }
}