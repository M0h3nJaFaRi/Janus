using Common.Application.Cqrs.Abstractions.Queries;
using Janus.Application.Contracts.Reporting.AssetProfitLoss;
using Janus.Application.Contracts.Reporting.BalanceSheet;
using Janus.Application.Contracts.Reporting.NetWorth;

namespace Janus.Application.Contracts.Reporting.AsOf;

/// <summary>RPT-09 reproducible time-machine snapshot at a civil date.</summary>
public sealed record GetAsOfReportQuery(
    Guid LedgerId,
    DateOnly AsOfOn,
    DateOnly? InflationBaseOn) : IQuery<AsOfReportDto>;