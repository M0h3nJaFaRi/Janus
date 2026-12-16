using Janus.Application.Contracts.Ingestion.Rules.Enums;

namespace Janus.Application.Contracts.Ingestion.Rules;

public sealed record IngestionRuleSummaryDto(
    Guid Id,
    string Name,
    bool IsEnabled,
    ushort SortOrder,
    bool StopProcessing);

public sealed record ProposedIngestionRuleActionDto(
    IngestionRuleActionTypeApi ActionType,
    IReadOnlyDictionary<string, string> Parameters);

public sealed record IngestionRuleDryRunMatchDto(
    Guid RuleId,
    string RuleName,
    bool StopProcessing,
    IReadOnlyList<ProposedIngestionRuleActionDto> ProposedActions);

public sealed record IngestionRuleDryRunResultDto(
    Guid LedgerId,
    bool DryRun,
    IReadOnlyList<IngestionRuleDryRunMatchDto> Matches);

/// <summary>Execution log entry shape (persisted on apply; returned in dry-run only).</summary>
public sealed record IngestionRuleExecutionLogEntryDto(
    Guid LedgerId,
    Guid RuleId,
    IngestionRuleTargetKindApi TargetKind,
    Guid TargetId,
    DateTimeOffset AppliedAtUtc,
    bool DryRun,
    string OutcomeJson,
    string CorrelationId);