using Common.Application.Cqrs.Abstractions.Commands;

namespace Janus.Application.Contracts.LedgerRecurring;

public sealed record UpdateLedgerRecurringRuleCommand(
    Guid LedgerId,
    Guid RuleId,
    string Name,
    decimal Amount,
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