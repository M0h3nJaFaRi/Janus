using Janus.Application.Contracts.Ingestion.Automation.Enums;

namespace Janus.Application.Contracts.Ingestion.Automation;

public sealed record RecurringSuggestionDto(
    Guid Id,
    string PatternKey,
    RecurringSuggestionStatusApi Status,
    decimal TypicalAmount,
    string CurrencyCode,
    int CadenceDays,
    int OccurrenceCount,
    DateOnly LastOccurredOn,
    DateOnly NextPredictedOn,
    decimal AmountToleranceRatio);

public sealed record ReconciliationSessionDto(
    Guid Id,
    ulong LiquidAccountId,
    DateOnly StatementEndingOn,
    decimal StatementEndingBalance,
    string CurrencyCode,
    ReconciliationSessionStatusApi Status,
    decimal ClearedLedgerBalance,
    decimal Difference,
    IReadOnlyList<ReconciliationLineDto> Lines);

public sealed record ReconciliationLineDto(
    Guid LedgerTransactionId,
    bool IsCleared,
    DateOnly? ClearedOn);

public sealed record AnomalyFlagDto(
    Guid Id,
    AnomalyFlagKindApi Kind,
    AnomalyFlagStatusApi Status,
    Guid TargetTransactionId,
    Guid? RelatedTransactionId,
    Guid? CategoryId,
    string ReasonJson,
    DateTimeOffset DetectedAtUtc);