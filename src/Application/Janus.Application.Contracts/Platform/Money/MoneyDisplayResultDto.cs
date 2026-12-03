namespace Janus.Application.Contracts.Platform.Money;

public sealed record MoneyDisplayResultDto(
    decimal AmountRials,
    decimal AmountTomans,
    string Formatted);