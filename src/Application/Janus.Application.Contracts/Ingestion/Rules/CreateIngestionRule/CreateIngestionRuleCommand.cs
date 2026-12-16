using Common.Application.Cqrs.Abstractions.Commands;

namespace Janus.Application.Contracts.Ingestion.Rules.CreateIngestionRule;

public sealed record CreateIngestionRuleCommand(
    Guid LedgerId,
    string Name,
    bool IsEnabled,
    ushort SortOrder,
    bool StopProcessing,
    string DefinitionJson,
    Guid IdempotencyId) : IIdempotentCommand<IngestionRuleSummaryDto>;