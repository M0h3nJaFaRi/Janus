using Janus.Application.Contracts.Reporting.AssetProfitLoss;
using Janus.Application.Contracts.Reporting.BalanceSheet;
using Janus.Application.Contracts.Reporting.NetWorth;

namespace Janus.Application.Contracts.Reporting.AsOf;

public sealed record AsOfReportDto(
    Guid LedgerId,
    DateOnly AsOfOn,
    BalanceSheetReportDto BalanceSheet,
    AssetProfitLossReportDto AssetProfitLoss,
    NetWorthReportDto NetWorth);