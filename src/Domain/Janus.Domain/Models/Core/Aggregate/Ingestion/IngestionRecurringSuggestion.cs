using Common.Domain.Core;
using Common.Domain.Events;
using Janus.Domain.Models.Core.Abstractions;
using Janus.Domain.Models.Core.Aggregate.Ingestion.Enums;
using Janus.Domain.Models.Core.Aggregate.Ingestion.Events;
using Janus.Domain.Models.Core.Aggregate.LedgerTransactions.Enums;

namespace Janus.Domain.Models.Core.Aggregate.Ingestion;

/// <summary>Detected recurring pattern suggestion (ING-04); never auto-posts.</summary>
public sealed class IngestionRecurringSuggestion : AggregateRoot<Guid>, ILedgerScoped
{
    private IngestionRecurringSuggestion()
    {
        PatternKey = null!;
        CurrencyCode = null!;
    }

    public Guid LedgerId { get; private set; }

    public string PatternKey { get; private set; }

    public RecurringSuggestionStatus Status { get; private set; }

    public LedgerTransactionKind Kind { get; private set; }

    public ulong PrimaryAccountId { get; private set; }

    public ulong CounterAccountId { get; private set; }

    public string? Memo { get; private set; }

    public decimal TypicalAmount { get; private set; }

    public string CurrencyCode { get; private set; }

    public int CadenceDays { get; private set; }

    public int OccurrenceCount { get; private set; }

    public DateOnly LastOccurredOn { get; private set; }

    public DateOnly NextPredictedOn { get; private set; }

    public decimal AmountToleranceRatio { get; private set; }

    public static IngestionRecurringSuggestion Create(
        Guid id,
        Guid ledgerId,
        string patternKey,
        LedgerTransactionKind kind,
        ulong primaryAccountId,
        ulong counterAccountId,
        string? memo,
        decimal typicalAmount,
        string currencyCode,
        int cadenceDays,
        int occurrenceCount,
        DateOnly lastOccurredOn,
        DateOnly nextPredictedOn,
        decimal amountToleranceRatio,
        ulong? createdBy = null,
        DateTimeOffset occurredAtUtc = default)
    {
        var at = DomainEventTiming.Resolve(occurredAtUtc);

        var row = new IngestionRecurringSuggestion(id, createdBy)
            .SetLedgerId(ledgerId)
            .SetPatternKey(patternKey)
            .SetStatus(RecurringSuggestionStatus.Pending)
            .SetKind(kind)
            .SetPrimaryAccountId(primaryAccountId)
            .SetCounterAccountId(counterAccountId)
            .SetMemo(memo)
            .SetTypicalAmount(typicalAmount)
            .SetCurrencyCode(currencyCode)
            .SetCadenceDays(cadenceDays)
            .SetOccurrenceCount(occurrenceCount)
            .SetLastOccurredOn(lastOccurredOn)
            .SetNextPredictedOn(nextPredictedOn)
            .SetAmountToleranceRatio(amountToleranceRatio);

        row.RaiseDomainEvent(new IngestionRecurringSuggestionCreatedEvent(ledgerId, id, at));
        return row;
    }

    public void Refresh(
        decimal typicalAmount,
        int cadenceDays,
        int occurrenceCount,
        DateOnly lastOccurredOn,
        DateOnly nextPredictedOn,
        ulong? modifiedBy = null,
        DateTimeOffset occurredAtUtc = default)
    {
        SetTypicalAmount(typicalAmount);
        SetCadenceDays(cadenceDays);
        SetOccurrenceCount(occurrenceCount);
        SetLastOccurredOn(lastOccurredOn);
        SetNextPredictedOn(nextPredictedOn);
        SetStatus(RecurringSuggestionStatus.Pending);

        Touch(modifiedBy);
        RaiseDomainEvent(new IngestionRecurringSuggestionEditedEvent(LedgerId, Id, DomainEventTiming.Resolve(occurredAtUtc)));
    }

    public void Dismiss(ulong? modifiedBy = null, DateTimeOffset occurredAtUtc = default)
    {
        SetStatus(RecurringSuggestionStatus.Dismissed);
        Touch(modifiedBy);
        RaiseDomainEvent(new IngestionRecurringSuggestionEditedEvent(LedgerId, Id, DomainEventTiming.Resolve(occurredAtUtc)));
    }

    internal IngestionRecurringSuggestion SetLedgerId(Guid ledgerId) { LedgerId = ledgerId; return this; }
    internal IngestionRecurringSuggestion SetPatternKey(string key) { PatternKey = key.Trim(); return this; }
    internal IngestionRecurringSuggestion SetStatus(RecurringSuggestionStatus status) { Status = status; return this; }
    internal IngestionRecurringSuggestion SetKind(LedgerTransactionKind kind) { Kind = kind; return this; }
    internal IngestionRecurringSuggestion SetPrimaryAccountId(ulong id) { PrimaryAccountId = id; return this; }
    internal IngestionRecurringSuggestion SetCounterAccountId(ulong id) { CounterAccountId = id; return this; }
    internal IngestionRecurringSuggestion SetMemo(string? memo) { Memo = string.IsNullOrWhiteSpace(memo) ? null : memo.Trim(); return this; }
    internal IngestionRecurringSuggestion SetTypicalAmount(decimal amount) { TypicalAmount = amount; return this; }
    internal IngestionRecurringSuggestion SetCurrencyCode(string code) { CurrencyCode = code.Trim().ToUpperInvariant(); return this; }
    internal IngestionRecurringSuggestion SetCadenceDays(int days) { CadenceDays = days; return this; }
    internal IngestionRecurringSuggestion SetOccurrenceCount(int count) { OccurrenceCount = count; return this; }
    internal IngestionRecurringSuggestion SetLastOccurredOn(DateOnly on) { LastOccurredOn = on; return this; }
    internal IngestionRecurringSuggestion SetNextPredictedOn(DateOnly on) { NextPredictedOn = on; return this; }
    internal IngestionRecurringSuggestion SetAmountToleranceRatio(decimal ratio) { AmountToleranceRatio = ratio; return this; }

    private IngestionRecurringSuggestion(Guid id, ulong? createdBy) : base(id, createdBy)
    {
        PatternKey = null!;
        CurrencyCode = null!;
    }
}