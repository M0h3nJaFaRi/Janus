namespace Janus.Application.Contracts.Reporting.BalanceSheet;

public sealed record BalanceSheetAccountLineDto(
    ulong AccountId,
    string Name,
    string AccountType,
    decimal FunctionalBalance);

public sealed record BalanceSheetReportDto(
    Guid LedgerId,
    DateOnly AsOfOn,
    string FunctionalCurrencyCode,
    IReadOnlyList<BalanceSheetAccountLineDto> Assets,
    IReadOnlyList<BalanceSheetAccountLineDto> Liabilities,
    decimal TotalAssets,
    decimal TotalLiabilities,
    decimal NetWorthFunctional);