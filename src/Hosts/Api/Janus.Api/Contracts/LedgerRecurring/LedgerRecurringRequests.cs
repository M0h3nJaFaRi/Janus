using Janus.Application.Contracts.LedgerRecurring;

namespace Janus.Api.Contracts.LedgerRecurring;

public sealed class CreateLedgerRecurringRuleRequest
{
    public required string Name { get; init; }
    public LedgerRecurringTransactionKindApi TransactionKind { get; init; }
    public decimal Amount { get; init; }
    public ulong PrimaryAccountId { get; init; }
    public ulong CounterAccountId { get; init; }
    public string? Memo { get; init; }
    public Guid? CategoryId { get; init; }
    public decimal? ExchangeRate { get; init; }
    public DateOnly ScheduleStartOn { get; init; }
    public DateOnly? ScheduleEndOn { get; init; }
    public LedgerRecurringFrequencyApi Frequency { get; init; }
    public ushort Interval { get; init; } = 1;
    public DayOfWeek? DayOfWeek { get; init; }
    public byte? DayOfMonth { get; init; }
    public byte? MonthOfYear { get; init; }
}

public sealed class UpdateLedgerRecurringRuleRequest
{
    public required string Name { get; init; }
    public decimal Amount { get; init; }
    public string? Memo { get; init; }
    public Guid? CategoryId { get; init; }
    public decimal? ExchangeRate { get; init; }
    public DateOnly ScheduleStartOn { get; init; }
    public DateOnly? ScheduleEndOn { get; init; }
    public LedgerRecurringFrequencyApi Frequency { get; init; }
    public ushort Interval { get; init; } = 1;
    public DayOfWeek? DayOfWeek { get; init; }
    public byte? DayOfMonth { get; init; }
    public byte? MonthOfYear { get; init; }
}

public sealed class EditLedgerRecurringOccurrenceRequest
{
    public decimal? AmountOverride { get; init; }
    public DateOnly? OccurredOnOverride { get; init; }
    public string? MemoOverride { get; init; }
}