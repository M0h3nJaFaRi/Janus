using Janus.Application.Contracts.Ingestion.Automation;
using Janus.Application.Contracts.Ingestion.Automation.Enums;
using Janus.Domain.Models.Core.Aggregate.Ingestion;
using Janus.Domain.Models.Core.Aggregate.Ingestion.Entities;
using Janus.Domain.Models.Core.Aggregate.Ingestion.Enums;

namespace Janus.Application.Ingestion;

internal static class IngestionAutomationMapper
{
    public static RecurringSuggestionDto ToDto(IngestionRecurringSuggestion row) =>
        new(
            row.Id,
            row.PatternKey,
            ToApi(row.Status),
            row.TypicalAmount,
            row.CurrencyCode,
            row.CadenceDays,
            row.OccurrenceCount,
            row.LastOccurredOn,
            row.NextPredictedOn,
            row.AmountToleranceRatio);

    public static ReconciliationSessionDto ToDto(
        ReconciliationSession session,
        decimal clearedLedgerBalance,
        decimal difference) =>
        new(
            session.Id,
            session.LiquidAccountId,
            session.StatementEndingOn,
            session.StatementEndingBalance,
            session.CurrencyCode,
            ToApi(session.Status),
            clearedLedgerBalance,
            difference,
            session.Lines.Select(l => new ReconciliationLineDto(l.LedgerTransactionId, l.IsCleared, l.ClearedOn)).ToList());

    public static AnomalyFlagDto ToDto(IngestionAnomalyFlag flag) =>
        new(
            flag.Id,
            ToApi(flag.Kind),
            ToApi(flag.Status),
            flag.TargetTransactionId,
            flag.RelatedTransactionId,
            flag.CategoryId,
            flag.ReasonJson,
            flag.DetectedAtUtc);

    private static RecurringSuggestionStatusApi ToApi(RecurringSuggestionStatus status) =>
        status switch
        {
            RecurringSuggestionStatus.Pending => RecurringSuggestionStatusApi.Pending,
            RecurringSuggestionStatus.Dismissed => RecurringSuggestionStatusApi.Dismissed,
            _ => RecurringSuggestionStatusApi.Pending,
        };

    private static ReconciliationSessionStatusApi ToApi(ReconciliationSessionStatus status) =>
        status switch
        {
            ReconciliationSessionStatus.Open => ReconciliationSessionStatusApi.Open,
            ReconciliationSessionStatus.Closed => ReconciliationSessionStatusApi.Closed,
            _ => ReconciliationSessionStatusApi.Open,
        };

    private static AnomalyFlagKindApi ToApi(AnomalyFlagKind kind) =>
        kind switch
        {
            AnomalyFlagKind.CategoryAmount => AnomalyFlagKindApi.CategoryAmount,
            AnomalyFlagKind.DuplicateTransaction => AnomalyFlagKindApi.DuplicateTransaction,
            _ => AnomalyFlagKindApi.CategoryAmount,
        };

    private static AnomalyFlagStatusApi ToApi(AnomalyFlagStatus status) =>
        status switch
        {
            AnomalyFlagStatus.Open => AnomalyFlagStatusApi.Open,
            AnomalyFlagStatus.Dismissed => AnomalyFlagStatusApi.Dismissed,
            _ => AnomalyFlagStatusApi.Open,
        };
}