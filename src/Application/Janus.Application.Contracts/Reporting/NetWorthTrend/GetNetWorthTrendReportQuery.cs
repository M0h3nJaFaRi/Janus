using Common.Application.Cqrs.Abstractions.Queries;

namespace Janus.Application.Contracts.Reporting.NetWorthTrend;

/// <summary>RPT-06 net worth over civil month-ends.</summary>
public sealed record GetNetWorthTrendReportQuery(Guid LedgerId, DateOnly From, DateOnly To) : IQuery<NetWorthTrendReportDto>;