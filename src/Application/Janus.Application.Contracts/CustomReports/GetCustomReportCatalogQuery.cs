using Common.Application.Cqrs.Abstractions.Queries;

namespace Janus.Application.Contracts.CustomReports;

public sealed record GetCustomReportCatalogQuery(Guid LedgerId) : IQuery<CustomReportCatalogDto>;