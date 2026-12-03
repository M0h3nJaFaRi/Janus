using Janus.Application.Contracts.Platform.Currencies;

namespace Janus.Application.Platform.Ports;

/// <summary>Reads the platform ISO currency catalog (LED-07).</summary>
public interface IPlatformCurrencyCatalog
{
    Task<IReadOnlyList<PlatformCurrencyDto>> ListAsync(CancellationToken cancellationToken = default);
}