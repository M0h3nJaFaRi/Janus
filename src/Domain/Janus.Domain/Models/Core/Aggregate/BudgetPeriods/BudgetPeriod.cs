using Common.Domain.Events;
using Common.Domain.Core;
using Janus.Domain.Models.Core.Abstractions;
using Janus.Domain.Models.Core.Aggregate.BudgetPeriods.Enums;
using Janus.Domain.Models.Core.Aggregate.BudgetPeriods.Events;
using Janus.Domain.Models.Core.Services;

namespace Janus.Domain.Models.Core.Aggregate.BudgetPeriods;

/// <summary>
/// Ledger-scoped planning period (Jalali month by default, M2 B1).
/// </summary>
public sealed class BudgetPeriod : AggregateRoot<Guid>, ILedgerScoped
{
    /// <summary>EF Core materialization only.</summary>
    private BudgetPeriod() { }

    private BudgetPeriod(Guid id, ulong? createdBy) : base(id, createdBy) { }

    /// <inheritdoc />
    public Guid LedgerId { get; private set; }

    /// <summary>
    /// Calendar semantics used to derive boundaries.
    /// </summary>
    public BudgetPeriodCalendarKind CalendarKind { get; private set; }

    /// <summary>
    /// Jalali year when <see cref="CalendarKind"/> is Jalali.
    /// </summary>
    public int JalaliYear { get; private set; }

    /// <summary>
    /// Jalali month (1–12) when <see cref="CalendarKind"/> is Jalali.
    /// </summary>
    public int JalaliMonth { get; private set; }

    /// <summary>
    /// Inclusive period start (Gregorian civil date).
    /// </summary>
    public DateOnly StartOn { get; private set; }

    /// <summary>
    /// Inclusive period end (Gregorian civil date).
    /// </summary>
    public DateOnly EndOn { get; private set; }

    /// <summary>
    /// Creates a Jalali month budget period with precomputed bounds.
    /// </summary>
    public static BudgetPeriod CreateJalaliMonth(
        Guid id,
        Guid ledgerId,
        int jalaliYear,
        int jalaliMonth,
        ulong? createdBy = null,
        DateTimeOffset occurredAtUtc = default)
    {
        if (jalaliMonth is < 1 or > 12)
            throw new ArgumentOutOfRangeException(nameof(jalaliMonth));

        var bounds = JalaliBudgetPeriodBoundaries.ForJalaliMonth(jalaliYear, jalaliMonth);
        var at = DomainEventTiming.Resolve(occurredAtUtc);

        var period = new BudgetPeriod(id, createdBy)
            .SetLedgerId(ledgerId)
            .SetCalendarKind(BudgetPeriodCalendarKind.Jalali)
            .SetJalaliYear(jalaliYear)
            .SetJalaliMonth(jalaliMonth)
            .SetStartOn(bounds.StartInclusive)
            .SetEndOn(bounds.EndInclusive);

        period.RaiseDomainEvent(new BudgetPeriodCreatedEvent(ledgerId, period.Id, at));
        return period;
    }

    /// <summary>
    /// Whether a civil date falls inside this period.
    /// </summary>
    public bool Contains(DateOnly date) =>
        JalaliBudgetPeriodBoundaries.Contains(date, new JalaliBudgetPeriodBoundaries.PeriodBounds(StartOn, EndOn));

    internal BudgetPeriod SetLedgerId(Guid ledgerId)
    {
        LedgerId = ledgerId;
        return this;
    }

    internal BudgetPeriod SetCalendarKind(BudgetPeriodCalendarKind calendarKind)
    {
        CalendarKind = calendarKind;
        return this;
    }

    internal BudgetPeriod SetJalaliYear(int jalaliYear)
    {
        JalaliYear = jalaliYear;
        return this;
    }

    internal BudgetPeriod SetJalaliMonth(int jalaliMonth)
    {
        JalaliMonth = jalaliMonth;
        return this;
    }

    internal BudgetPeriod SetStartOn(DateOnly startOn)
    {
        StartOn = startOn;
        return this;
    }

    internal BudgetPeriod SetEndOn(DateOnly endOn)
    {
        EndOn = endOn;
        return this;
    }
}