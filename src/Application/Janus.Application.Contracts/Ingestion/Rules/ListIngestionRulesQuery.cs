using Common.Application.Cqrs.Abstractions.Queries;

namespace Janus.Application.Contracts.Ingestion.Rules;

public sealed record ListIngestionRulesQuery(Guid LedgerId) : IQuery<IReadOnlyList<IngestionRuleSummaryDto>>;