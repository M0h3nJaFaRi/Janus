using Common.Application.Cqrs.Abstractions.Queries;

namespace Janus.Application.Contracts.Reporting.AssetProfitLoss;

/// <summary>RPT-05 asset realized and unrealized P&amp;L.</summary>
public sealed record GetAssetProfitLossReportQuery(Guid LedgerId, DateOnly? AsOfOn) : IQuery<AssetProfitLossReportDto>;