using Common.Domain.Core;
using Janus.Domain.Models.Core.Abstractions;
using Janus.Domain.Models.Core.Aggregate.BudgetPeriods.Enums;

namespace Janus.Domain.Models.Core.Aggregate.BudgetLedgerSettings;

/// <summary>
/// Per-ledger budgeting preferences (calendar kind, B1).
/// </summary>
public sealed class BudgetLedgerSettings : AggregateRoot<Guid>, ILedgerScoped
{
    private BudgetLedgerSettings() { }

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
        ulong? createdBy = null)
    {
        if (id != ledgerId)
            throw new ArgumentException("Settings id must equal ledger id for one-row-per-ledger.", nameof(id));

        return new BudgetLedgerSettings(id, createdBy)
        {
            LedgerId = ledgerId,
            CalendarKind = calendarKind,
            EmergencyFundTargetMonths = 6,
        };
    }

    /// <summary>
    /// Updates the calendar kind (only Jalali supported in B1).
    /// </summary>
    public void SetCalendarKind(BudgetPeriodCalendarKind calendarKind, ulong? modifiedBy = null)
    {
        CalendarKind = calendarKind;
        Touch(modifiedBy);
    }

    /// <summary>Configures emergency fund sizing inputs (BUD-05).</summary>
    public void ConfigureEmergencyFund(
        decimal monthlyBaseline,
        int targetMonths,
        Guid? emergencyFundGoalId,
        ulong? modifiedBy = null)
    {
        if (monthlyBaseline < 0m)
            throw new ArgumentOutOfRangeException(nameof(monthlyBaseline));

        if (targetMonths <= 0)
            throw new ArgumentOutOfRangeException(nameof(targetMonths));

        EmergencyFundMonthlyBaseline = monthlyBaseline;
        EmergencyFundTargetMonths = targetMonths;
        EmergencyFundGoalId = emergencyFundGoalId;
        Touch(modifiedBy);
    }

    private BudgetLedgerSettings(Guid id, ulong? createdBy) : base(id, createdBy) { }
}