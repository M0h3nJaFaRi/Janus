namespace Janus.Application.Contracts.Reporting.NetWorthTrend;

public sealed record NetWorthTrendPointDto(
    DateOnly AsOfOn,
    decimal TotalAssets,
    decimal TotalLiabilities,
    decimal NetWorthFunctional);

public sealed record NetWorthTrendReportDto(
    Guid LedgerId,
    DateOnly From,
    DateOnly To,
    string FunctionalCurrencyCode,
    IReadOnlyList<NetWorthTrendPointDto> Points);