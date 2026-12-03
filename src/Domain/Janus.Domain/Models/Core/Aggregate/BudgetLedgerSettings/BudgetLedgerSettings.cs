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

    private BudgetLedgerSettings(Guid id, ulong? createdBy) : base(id, createdBy) { }
}