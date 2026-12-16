using Janus.Application.Contracts.Ingestion.Rules;

namespace Janus.Application.Ingestion.Ports;

/// <summary>Persists rule execution log rows (apply path). Dry-run B2 does not invoke this.</summary>
public interface IIngestionRuleExecutionRecorder
{
    Task RecordAsync(IngestionRuleExecutionLogEntryDto entry, CancellationToken cancellationToken = default);
}