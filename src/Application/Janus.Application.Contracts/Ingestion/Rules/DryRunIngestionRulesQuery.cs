namespace Janus.Application.Contracts.Ingestion.Rules;

using Common.Application.Cqrs.Abstractions.Queries;

/// <summary>Evaluates enabled rules for a transaction snapshot without writes (ING-03).</summary>
public sealed record DryRunIngestionRulesQuery(
    Guid LedgerId,
    Guid? LedgerTransactionId,
    decimal Amount,
    DateOnly OccurredOn,
    string? PayeeText,
    ulong PrimaryAccountId,
    ulong CounterAccountId,
    IReadOnlyList<Guid> CategoryIds,
    IReadOnlyList<Guid> TagIds) : IQuery<IngestionRuleDryRunResultDto>;