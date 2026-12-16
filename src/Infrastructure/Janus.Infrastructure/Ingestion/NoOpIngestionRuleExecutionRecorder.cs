using Janus.Application.Contracts.Ingestion.Rules;
using Janus.Application.Ingestion.Ports;

namespace Janus.Infrastructure.Ingestion;

/// <summary>Default execution log sink until apply mode is implemented.</summary>
internal sealed class NoOpIngestionRuleExecutionRecorder : IIngestionRuleExecutionRecorder
{
    public Task RecordAsync(IngestionRuleExecutionLogEntryDto entry, CancellationToken cancellationToken = default) =>
        Task.CompletedTask;
}