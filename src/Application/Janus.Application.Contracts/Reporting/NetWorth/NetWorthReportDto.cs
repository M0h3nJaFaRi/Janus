namespace Janus.Application.Contracts.Reporting.NetWorth;

public sealed record NetWorthBasisLineDto(string Unit, decimal? Amount, string? UnavailableReason);

public sealed record NetWorthBasisBreakdownDto(
    NetWorthBasisLineDto Irr,
    NetWorthBasisLineDto Usd,
    NetWorthBasisLineDto GoldGram);

public sealed record NetWorthInflationDto(
    DateOnly? BaseOn,
    decimal? IndexAtAsOf,
    decimal? IndexAtBase,
    decimal? RealNetWorthFunctional);

public sealed record NetWorthReportDto(
    Guid LedgerId,
    DateOnly AsOfOn,
    string FunctionalCurrencyCode,
    decimal TotalAssets,
    decimal TotalLiabilities,
    decimal NetWorthFunctional,
    NetWorthBasisBreakdownDto Bases,
    NetWorthInflationDto? Inflation);