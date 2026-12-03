using Janus.Application.Contracts.LedgerRecurring;
using Janus.Domain.Models.Core.Aggregate.LedgerRecurringRules;
using Janus.Domain.Models.Core.Aggregate.LedgerRecurringRules.Enums;
using Janus.Domain.Models.Core.Aggregate.LedgerTransactions.Enums;

namespace Janus.Application.LedgerRecurring;

internal static class RecurringMapping
{
    public static LedgerRecurringRuleDto ToDto(this LedgerRecurringRule rule) =>
        new(
            rule.Id,
            rule.LedgerId,
            rule.Name,
            rule.Status.ToApi(),
            rule.TransactionKind.ToApi(),
            rule.Amount,
            rule.CurrencyCode,
            rule.PrimaryAccountId,
            rule.CounterAccountId,
            rule.Memo,
            rule.CategoryId,
            rule.ExchangeRate,
            rule.ScheduleStartOn,
            rule.ScheduleEndOn,
            rule.Frequency.ToApi(),
            rule.Interval,
            rule.DayOfWeek,
            rule.DayOfMonth,
            rule.MonthOfYear);

    public static LedgerRecurringOccurrenceDto ToDto(this LedgerRecurringOccurrence occurrence) =>
        new(
            occurrence.Id,
            occurrence.LedgerId,
            occurrence.RuleId,
            occurrence.ScheduledOn,
            occurrence.Status.ToApi(),
            occurrence.LedgerTransactionId,
            occurrence.AmountOverride,
            occurrence.OccurredOnOverride,
            occurrence.MemoOverride);

    public static LedgerRecurringFrequency ToDomain(this LedgerRecurringFrequencyApi value) =>
        (LedgerRecurringFrequency)value;

    public static LedgerRecurringFrequencyApi ToApi(this LedgerRecurringFrequency value) =>
        (LedgerRecurringFrequencyApi)value;

    public static LedgerRecurringRuleStatusApi ToApi(this LedgerRecurringRuleStatus value) =>
        (LedgerRecurringRuleStatusApi)value;

    public static LedgerRecurringOccurrenceStatusApi ToApi(this LedgerRecurringOccurrenceStatus value) =>
        (LedgerRecurringOccurrenceStatusApi)value;

    public static LedgerTransactionKind ToDomain(this LedgerRecurringTransactionKindApi value) =>
        (LedgerTransactionKind)value;

    public static LedgerRecurringTransactionKindApi ToApi(this LedgerTransactionKind value) =>
        (LedgerRecurringTransactionKindApi)value;
}