using Common.Application.Cqrs.Abstractions.Commands;
using Common.Application.Cqrs.Abstractions.Queries;

namespace Janus.Application.Contracts.Ingestion.Automation;

public sealed record RefreshRecurringSuggestionsCommand(
    Guid LedgerId,
    decimal AmountToleranceRatio,
    int CadenceToleranceDays,
    Guid IdempotencyId) : IIdempotentCommand<IReadOnlyList<RecurringSuggestionDto>>;

public sealed record DismissRecurringSuggestionCommand(
    Guid LedgerId,
    Guid SuggestionId,
    Guid IdempotencyId) : IIdempotentCommand<RecurringSuggestionDto>;

public sealed record ListRecurringSuggestionsQuery(Guid LedgerId) : IQuery<IReadOnlyList<RecurringSuggestionDto>>;

public sealed record OpenReconciliationSessionCommand(
    Guid LedgerId,
    ulong LiquidAccountId,
    DateOnly StatementEndingOn,
    decimal StatementEndingBalance,
    string CurrencyCode,
    Guid IdempotencyId) : IIdempotentCommand<ReconciliationSessionDto>;

public sealed record MarkReconciliationClearedCommand(
    Guid LedgerId,
    Guid SessionId,
    Guid LedgerTransactionId,
    DateOnly ClearedOn,
    Guid IdempotencyId) : IIdempotentCommand<ReconciliationSessionDto>;

public sealed record GetReconciliationSessionQuery(Guid LedgerId, Guid SessionId) : IQuery<ReconciliationSessionDto>;

public sealed record ScanIngestionAnomaliesCommand(
    Guid LedgerId,
    int DuplicateWindowDays,
    Guid IdempotencyId) : IIdempotentCommand<IReadOnlyList<AnomalyFlagDto>>;

public sealed record DismissAnomalyFlagCommand(
    Guid LedgerId,
    Guid FlagId,
    Guid IdempotencyId) : IIdempotentCommand<AnomalyFlagDto>;

public sealed record ListAnomalyFlagsQuery(Guid LedgerId) : IQuery<IReadOnlyList<AnomalyFlagDto>>;