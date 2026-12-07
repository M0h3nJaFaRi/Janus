using Common.Domain.Core;
using Common.Domain.Events;
using Janus.Domain.Models.Core.Abstractions;
using Janus.Domain.Models.Core.Aggregate.LedgerRecurringRules.Enums;
using Janus.Domain.Models.Core.Aggregate.LedgerRecurringRules.Events;
using Janus.Domain.Models.Core.Aggregate.LedgerTransactions.Enums;

namespace Janus.Domain.Models.Core.Aggregate.LedgerRecurringRules;

/// <summary>Recurring transaction template and schedule (LED-10).</summary>
public sealed class LedgerRecurringRule : AggregateRoot<Guid>, ILedgerScoped
{
    private LedgerRecurringRule()
    {
        Name = null!;
        CurrencyCode = null!;
    }

    /// <inheritdoc />
    public Guid LedgerId { get; private set; }

    /// <summary>User-facing label.</summary>
    public string Name { get; private set; }

    /// <summary>Rule lifecycle.</summary>
    public LedgerRecurringRuleStatus Status { get; private set; }

    /// <summary>Posted transaction kind.</summary>
    public LedgerTransactionKind TransactionKind { get; private set; }

    /// <summary>Template amount (positive).</summary>
    public decimal Amount { get; private set; }

    /// <summary>ISO 4217 code.</summary>
    public string CurrencyCode { get; private set; }

    /// <summary>Liquid or primary account id.</summary>
    public ulong PrimaryAccountId { get; private set; }

    /// <summary>Income, expense, or transfer counter account.</summary>
    public ulong CounterAccountId { get; private set; }

    /// <summary>Optional memo copied to postings.</summary>
    public string? Memo { get; private set; }

    /// <summary>Optional category for expense classification.</summary>
    public Guid? CategoryId { get; private set; }

    /// <summary>Transfer exchange rate when currencies differ.</summary>
    public decimal? ExchangeRate { get; private set; }

    /// <summary>First scheduled occurrence date.</summary>
    public DateOnly ScheduleStartOn { get; private set; }

    /// <summary>Last scheduled occurrence date when set.</summary>
    public DateOnly? ScheduleEndOn { get; private set; }

    /// <summary>Recurrence cadence.</summary>
    public LedgerRecurringFrequency Frequency { get; private set; }

    /// <summary>Every N frequency units (minimum 1).</summary>
    public ushort Interval { get; private set; }

    /// <summary>Weekday for weekly rules.</summary>
    public DayOfWeek? DayOfWeek { get; private set; }

    /// <summary>Day-of-month for monthly/yearly rules (1-31).</summary>
    public byte? DayOfMonth { get; private set; }

    /// <summary>Month for yearly rules (1-12).</summary>
    public byte? MonthOfYear { get; private set; }

    /// <summary>
    /// Creates a recurring rule.
    /// </summary>
    public static LedgerRecurringRule Create(
        Guid id,
        Guid ledgerId,
        string name,
        LedgerTransactionKind transactionKind,
        decimal amount,
        string currencyCode,
        ulong primaryAccountId,
        ulong counterAccountId,
        string? memo,
        Guid? categoryId,
        decimal? exchangeRate,
        DateOnly scheduleStartOn,
        DateOnly? scheduleEndOn,
        LedgerRecurringFrequency frequency,
        ushort interval,
        DayOfWeek? dayOfWeek,
        byte? dayOfMonth,
        byte? monthOfYear,
        ulong? createdBy = null,
        DateTimeOffset occurredAtUtc = default)
    {
        ValidateSchedule(frequency, interval, scheduleStartOn, scheduleEndOn, dayOfWeek, dayOfMonth, monthOfYear);
        if (amount <= 0m)
            throw new ArgumentOutOfRangeException(nameof(amount));
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentException.ThrowIfNullOrWhiteSpace(currencyCode);

        var at = DomainEventTiming.Resolve(occurredAtUtc);
        var rule = new LedgerRecurringRule(id, createdBy)
            .SetLedgerId(ledgerId)
            .SetName(name)
            .SetStatus(LedgerRecurringRuleStatus.Active)
            .SetTransactionKind(transactionKind)
            .SetAmount(amount)
            .SetCurrencyCode(currencyCode)
            .SetPrimaryAccountId(primaryAccountId)
            .SetCounterAccountId(counterAccountId)
            .SetMemo(memo)
            .SetCategoryId(categoryId)
            .SetExchangeRate(exchangeRate)
            .SetScheduleStartOn(scheduleStartOn)
            .SetScheduleEndOn(scheduleEndOn)
            .SetFrequency(frequency)
            .SetInterval(interval)
            .SetDayOfWeek(dayOfWeek)
            .SetDayOfMonth(dayOfMonth)
            .SetMonthOfYear(monthOfYear);

        rule.RaiseDomainEvent(new LedgerRecurringRuleCreatedEvent(ledgerId, id, at));
        return rule;
    }

    /// <summary>Applies editable template and schedule fields from <paramref name="input"/>.</summary>
    public void Update(LedgerRecurringRule input, ulong? modifiedBy = null, DateTimeOffset occurredAtUtc = default)
    {
        ArgumentNullException.ThrowIfNull(input);

        if (!HasChanges(input))
            return;

        ValidateSchedule(
            input.Frequency,
            input.Interval,
            input.ScheduleStartOn,
            input.ScheduleEndOn,
            input.DayOfWeek,
            input.DayOfMonth,
            input.MonthOfYear);

        SetName(input.Name);
        SetAmount(input.Amount);
        SetMemo(input.Memo);
        SetCategoryId(input.CategoryId);
        SetExchangeRate(input.ExchangeRate);
        SetScheduleStartOn(input.ScheduleStartOn);
        SetScheduleEndOn(input.ScheduleEndOn);
        SetFrequency(input.Frequency);
        SetInterval(input.Interval);
        SetDayOfWeek(input.DayOfWeek);
        SetDayOfMonth(input.DayOfMonth);
        SetMonthOfYear(input.MonthOfYear);

        Touch(modifiedBy);
        RaiseDomainEvent(new LedgerRecurringRuleEditedEvent(LedgerId, Id, DomainEventTiming.Resolve(occurredAtUtc)));
    }

    /// <summary>Pauses materialization.</summary>
    public void Pause(ulong? modifiedBy = null, DateTimeOffset occurredAtUtc = default)
    {
        if (Status == LedgerRecurringRuleStatus.Ended)
            throw new InvalidOperationException("Ended rules cannot be paused.");

        if (Status == LedgerRecurringRuleStatus.Paused)
            return;

        SetStatus(LedgerRecurringRuleStatus.Paused);
        Touch(modifiedBy);
        RaiseDomainEvent(new LedgerRecurringRuleEditedEvent(LedgerId, Id, DomainEventTiming.Resolve(occurredAtUtc)));
    }

    /// <summary>Resumes materialization.</summary>
    public void Resume(ulong? modifiedBy = null, DateTimeOffset occurredAtUtc = default)
    {
        if (Status == LedgerRecurringRuleStatus.Ended)
            throw new InvalidOperationException("Ended rules cannot be resumed.");

        if (Status == LedgerRecurringRuleStatus.Active)
            return;

        SetStatus(LedgerRecurringRuleStatus.Active);
        Touch(modifiedBy);
        RaiseDomainEvent(new LedgerRecurringRuleEditedEvent(LedgerId, Id, DomainEventTiming.Resolve(occurredAtUtc)));
    }

    /// <summary>Ends the rule permanently.</summary>
    public void End(ulong? modifiedBy = null, DateTimeOffset occurredAtUtc = default)
    {
        if (Status == LedgerRecurringRuleStatus.Ended)
            return;

        SetStatus(LedgerRecurringRuleStatus.Ended);
        Touch(modifiedBy);
        RaiseDomainEvent(new LedgerRecurringRuleEditedEvent(LedgerId, Id, DomainEventTiming.Resolve(occurredAtUtc)));
    }

    /// <summary>Soft-deletes the rule.</summary>
    public void Delete(ulong? deletedBy = null, DateTimeOffset occurredAtUtc = default)
    {
        MarkAsRemoved(deletedBy);
        var at = DomainEventTiming.Resolve(occurredAtUtc);
        RaiseDomainEvent(new LedgerRecurringRuleDeletedEvent(LedgerId, Id, at));
    }

    internal LedgerRecurringRule SetLedgerId(Guid ledgerId)
    {
        LedgerId = ledgerId;
        return this;
    }

    internal LedgerRecurringRule SetName(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        Name = name.Trim();
        return this;
    }

    internal LedgerRecurringRule SetStatus(LedgerRecurringRuleStatus status)
    {
        Status = status;
        return this;
    }

    internal LedgerRecurringRule SetTransactionKind(LedgerTransactionKind transactionKind)
    {
        TransactionKind = transactionKind;
        return this;
    }

    internal LedgerRecurringRule SetAmount(decimal amount)
    {
        if (amount <= 0m)
            throw new ArgumentOutOfRangeException(nameof(amount));
        Amount = amount;
        return this;
    }

    internal LedgerRecurringRule SetCurrencyCode(string currencyCode)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(currencyCode);
        CurrencyCode = currencyCode.Trim().ToUpperInvariant();
        return this;
    }

    internal LedgerRecurringRule SetPrimaryAccountId(ulong primaryAccountId)
    {
        PrimaryAccountId = primaryAccountId;
        return this;
    }

    internal LedgerRecurringRule SetCounterAccountId(ulong counterAccountId)
    {
        CounterAccountId = counterAccountId;
        return this;
    }

    internal LedgerRecurringRule SetMemo(string? memo)
    {
        Memo = string.IsNullOrWhiteSpace(memo) ? null : memo.Trim();
        return this;
    }

    internal LedgerRecurringRule SetCategoryId(Guid? categoryId)
    {
        CategoryId = categoryId;
        return this;
    }

    internal LedgerRecurringRule SetExchangeRate(decimal? exchangeRate)
    {
        ExchangeRate = exchangeRate;
        return this;
    }

    internal LedgerRecurringRule SetScheduleStartOn(DateOnly scheduleStartOn)
    {
        ScheduleStartOn = scheduleStartOn;
        return this;
    }

    internal LedgerRecurringRule SetScheduleEndOn(DateOnly? scheduleEndOn)
    {
        ScheduleEndOn = scheduleEndOn;
        return this;
    }

    internal LedgerRecurringRule SetFrequency(LedgerRecurringFrequency frequency)
    {
        Frequency = frequency;
        return this;
    }

    internal LedgerRecurringRule SetInterval(ushort interval)
    {
        if (interval < 1)
            throw new ArgumentOutOfRangeException(nameof(interval));
        Interval = interval;
        return this;
    }

    internal LedgerRecurringRule SetDayOfWeek(DayOfWeek? dayOfWeek)
    {
        DayOfWeek = dayOfWeek;
        return this;
    }

    internal LedgerRecurringRule SetDayOfMonth(byte? dayOfMonth)
    {
        DayOfMonth = dayOfMonth;
        return this;
    }

    internal LedgerRecurringRule SetMonthOfYear(byte? monthOfYear)
    {
        MonthOfYear = monthOfYear;
        return this;
    }

    internal bool HasChanges(LedgerRecurringRule input) =>
        Name != input.Name
        || Amount != input.Amount
        || Memo != input.Memo
        || CategoryId != input.CategoryId
        || ExchangeRate != input.ExchangeRate
        || ScheduleStartOn != input.ScheduleStartOn
        || ScheduleEndOn != input.ScheduleEndOn
        || Frequency != input.Frequency
        || Interval != input.Interval
        || DayOfWeek != input.DayOfWeek
        || DayOfMonth != input.DayOfMonth
        || MonthOfYear != input.MonthOfYear;

    private static void ValidateSchedule(
        LedgerRecurringFrequency frequency,
        ushort interval,
        DateOnly scheduleStartOn,
        DateOnly? scheduleEndOn,
        DayOfWeek? dayOfWeek,
        byte? dayOfMonth,
        byte? monthOfYear)
    {
        if (interval < 1)
            throw new ArgumentOutOfRangeException(nameof(interval));

        if (scheduleEndOn is { } end && end < scheduleStartOn)
            throw new ArgumentException("Schedule end must be on or after start.");

        switch (frequency)
        {
            case LedgerRecurringFrequency.Weekly when dayOfWeek is null:
                throw new ArgumentException("Weekly rules require dayOfWeek.");
            case LedgerRecurringFrequency.Monthly when dayOfMonth is null or < 1 or > 31:
                throw new ArgumentException("Monthly rules require dayOfMonth between 1 and 31.");
            case LedgerRecurringFrequency.Yearly:
                if (dayOfMonth is null or < 1 or > 31)
                    throw new ArgumentException("Yearly rules require dayOfMonth between 1 and 31.");
                if (monthOfYear is null or < 1 or > 12)
                    throw new ArgumentException("Yearly rules require monthOfYear between 1 and 12.");
                break;
        }
    }

    private LedgerRecurringRule(Guid id, ulong? createdBy) : base(id, createdBy)
    {
        Name = null!;
        CurrencyCode = null!;
    }
}