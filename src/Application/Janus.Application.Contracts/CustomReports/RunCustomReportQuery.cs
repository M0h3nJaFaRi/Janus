using Common.Application.Cqrs.Abstractions.Queries;

namespace Janus.Application.Contracts.CustomReports;

public sealed record RunCustomReportQuery(Guid LedgerId, CustomReportQuerySpecDto Spec) : IQuery<CustomReportResultDto>;