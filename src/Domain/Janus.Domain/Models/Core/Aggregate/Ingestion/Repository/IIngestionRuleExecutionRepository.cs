using Janus.Domain.Models.Core.Aggregate.Ingestion;

namespace Janus.Domain.Models.Core.Aggregate.Ingestion.Repository;

/// <summary>Append-only execution log persistence (apply mode; dry-run B2 stub).</summary>
public interface IIngestionRuleExecutionRepository
{
    Task AddAsync(IngestionRuleExecution execution, CancellationToken cancellationToken = default);
}