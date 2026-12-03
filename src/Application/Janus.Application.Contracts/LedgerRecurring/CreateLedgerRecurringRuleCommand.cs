using Common.Application.Cqrs.Abstractions.Commands;

namespace Janus.Application.Contracts.LedgerRecurring;

public sealed record CreateLedgerRecurringRuleCommand(
    Guid LedgerId,
    string Name,
    LedgerRecurringTransactionKindApi TransactionKind,
    decimal Amount,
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
    byte? MonthOfYear,
    Guid IdempotencyId) : IIdempotentCommand<LedgerRecurringRuleDto>;