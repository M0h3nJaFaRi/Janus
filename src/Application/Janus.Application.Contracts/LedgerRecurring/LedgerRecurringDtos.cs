namespace Janus.Application.Contracts.LedgerRecurring;

public enum LedgerRecurringFrequencyApi : byte
{
    Daily = 0,
    Weekly = 1,
    Monthly = 2,
    Yearly = 3,
}

public enum LedgerRecurringRuleStatusApi : byte
{
    Active = 0,
    Paused = 1,
    Ended = 2,
}

public enum LedgerRecurringOccurrenceStatusApi : byte
{
    Pending = 0,
    Posted = 1,
    Skipped = 2,
}

public enum LedgerRecurringTransactionKindApi : byte
{
    Income = 0,
    Expense = 1,
    Transfer = 2,
}

public sealed record LedgerRecurringRuleDto(
    Guid Id,
    Guid LedgerId,
    string Name,
    LedgerRecurringRuleStatusApi Status,
    LedgerRecurringTransactionKindApi TransactionKind,
    decimal Amount,
    string CurrencyCode,
    ulong PrimaryAccountId,
    ulong CounterAccountId,
    string? Memo,
    Guid? CategoryId,
    decimal? ExchangeRate,
    DateOnly ScheduleStartOn,
    DateOnly? ScheduleEndOn,
    LedgerRecurringFrequencyApi Frequency,
    ushort Interval,
    DayOfWeek? DayOfWeek,
    byte? DayOfMonth,
    byte? MonthOfYear);

public sealed record LedgerRecurringOccurrenceDto(
    Guid Id,
    Guid LedgerId,
    Guid RuleId,
    DateOnly ScheduledOn,
    LedgerRecurringOccurrenceStatusApi Status,
    Guid? LedgerTransactionId,
    decimal? AmountOverride,
    DateOnly? OccurredOnOverride,
    string? MemoOverride);

public sealed record MaterializeDueRecurringTransactionsResultDto(
    int RulesScanned,
    int OccurrencesScheduled,
    int OccurrencesPosted,
    int OccurrencesSkipped);