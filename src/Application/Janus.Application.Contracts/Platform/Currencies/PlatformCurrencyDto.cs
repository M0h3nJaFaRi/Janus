namespace Janus.Application.Contracts.Platform.Currencies;

public sealed record PlatformCurrencyDto(
    string CurrencyCode,
    string CurrencyName,
    string? Symbol,
    int DecimalPlaces);