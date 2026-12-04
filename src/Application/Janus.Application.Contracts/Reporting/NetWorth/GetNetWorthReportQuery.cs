using Common.Application.Cqrs.Abstractions.Queries;

namespace Janus.Application.Contracts.Reporting.NetWorth;

public sealed record GetNetWorthReportQuery(
    Guid LedgerId,
    DateOnly? AsOfOn,
    DateOnly? InflationBaseOn) : IQuery<NetWorthReportDto>;