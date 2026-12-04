using Common.Application.Cqrs.Abstractions.Queries;

namespace Janus.Application.Contracts.Reporting.BalanceSheet;

/// <summary>RPT-04 personal balance sheet at a point in time.</summary>
public sealed record GetBalanceSheetReportQuery(Guid LedgerId, DateOnly? AsOfOn) : IQuery<BalanceSheetReportDto>;