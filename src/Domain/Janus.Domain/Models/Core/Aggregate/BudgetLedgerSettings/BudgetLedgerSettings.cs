using Common.Domain.Core;
using Common.Domain.Events;
using Janus.Domain.Models.Core.Abstractions;
using Janus.Domain.Models.Core.Aggregate.BudgetLedgerSettings.Events;
using Janus.Domain.Models.Core.Aggregate.BudgetPeriods.Enums;

namespace Janus.Domain.Models.Core.Aggregate.BudgetLedgerSettings;

/// <summary>
/// Per-ledger budgeting preferences (calendar kind, B1).
/// </summary>
public sealed class BudgetLedgerSettings : AggregateRoot<Guid>, ILedgerScoped
{
    /// <summary>EF Core materialization only.</summary>
    private BudgetLedgerSettings() { }

    private BudgetLedgerSettings(Guid id, ulong? createdBy) : base(id, createdBy) { }

    /// <inheritdoc />
    public Guid LedgerId { get; private set; }

    /// <summary>
    /// Calendar used when opening new budget periods.
    /// </summary>
    public BudgetPeriodCalendarKind CalendarKind { get; private set; }

    /// <summary>Monthly expense baseline for emergency fund target (BUD-05).</summary>
    public decimal EmergencyFundMonthlyBaseline { get; private set; }

    /// <summary>Months of expenses to reserve (BUD-05).</summary>
    public int EmergencyFundTargetMonths { get; private set; }

    /// <summary>Linked emergency-fund savings goal when configured.</summary>
    public Guid? EmergencyFundGoalId { get; private set; }

    /// <summary>
    /// Creates settings for a ledger (default Jalali).
    /// </summary>
    public static BudgetLedgerSettings Create(
        Guid id,
        Guid ledgerId,
        BudgetPeriodCalendarKind calendarKind = BudgetPeriodCalendarKind.Jalali,
        decimal emergencyFundMonthlyBaseline = 0m,
        int emergencyFundTargetMonths = 6,
        Guid? emergencyFundGoalId = null,
        ulong? createdBy = null,
        DateTimeOffset occurredAtUtc = default)
    {
        if (id != ledgerId)
            throw new ArgumentException("Settings id must equal ledger id for one-row-per-ledger.", nameof(id));

        var at = DomainEventTiming.Resolve(occurredAtUtc);

        var settings = new BudgetLedgerSettings(id, createdBy)
            .SetLedgerId(ledgerId)
            .SetCalendarKind(calendarKind)
            .SetEmergencyFundMonthlyBaseline(emergencyFundMonthlyBaseline)
            .SetEmergencyFundTargetMonths(emergencyFundTargetMonths)
            .SetEmergencyFundGoalId(emergencyFundGoalId);

        settings.RaiseDomainEvent(new BudgetLedgerSettingsCreatedEvent(settings.LedgerId, settings.Id, at));
        return settings;
    }

    /// <summary>
    /// Applies editable fields from <paramref name="input"/>.
    /// </summary>
    public void Update(BudgetLedgerSettings input, ulong? modifiedBy = null, DateTimeOffset occurredAtUtc = default)
    {
        ArgumentNullException.ThrowIfNull(input);

        if (!HasChanges(input))
            return;

        SetCalendarKind(input.CalendarKind);
        SetEmergencyFundMonthlyBaseline(input.EmergencyFundMonthlyBaseline);
        SetEmergencyFundTargetMonths(input.EmergencyFundTargetMonths);
        SetEmergencyFundGoalId(input.EmergencyFundGoalId);

        Touch(modifiedBy);
        RaiseDomainEvent(new BudgetLedgerSettingsEditedEvent(LedgerId, Id, DomainEventTiming.Resolve(occurredAtUtc)));
    }

    /// <summary>Soft-deletes ledger budget settings.</summary>
    public void Delete(ulong? deletedBy = null, DateTimeOffset occurredAtUtc = default)
    {
        MarkAsRemoved(deletedBy);
        RaiseDomainEvent(new BudgetLedgerSettingsDeletedEvent(LedgerId, Id, DomainEventTiming.Resolve(occurredAtUtc)));
    }

    internal BudgetLedgerSettings SetLedgerId(Guid ledgerId)
    {
        LedgerId = ledgerId;
        return this;
    }

    internal BudgetLedgerSettings SetCalendarKind(BudgetPeriodCalendarKind calendarKind)
    {
        CalendarKind = calendarKind;
        return this;
    }

    internal BudgetLedgerSettings SetEmergencyFundMonthlyBaseline(decimal monthlyBaseline)
    {
        if (monthlyBaseline < 0m)
            throw new ArgumentOutOfRangeException(nameof(monthlyBaseline));

        EmergencyFundMonthlyBaseline = monthlyBaseline;
        return this;
    }

    internal BudgetLedgerSettings SetEmergencyFundTargetMonths(int targetMonths)
    {
        if (targetMonths <= 0)
            throw new ArgumentOutOfRangeException(nameof(targetMonths));

        EmergencyFundTargetMonths = targetMonths;
        return this;
    }

    internal BudgetLedgerSettings SetEmergencyFundGoalId(Guid? emergencyFundGoalId)
    {
        EmergencyFundGoalId = emergencyFundGoalId;
        return this;
    }

    internal bool HasChanges(BudgetLedgerSettings input) =>
        CalendarKind != input.CalendarKind
        || EmergencyFundMonthlyBaseline != input.EmergencyFundMonthlyBaseline
        || EmergencyFundTargetMonths != input.EmergencyFundTargetMonths
        || EmergencyFundGoalId != input.EmergencyFundGoalId;
}