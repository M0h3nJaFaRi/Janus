using Common.Domain.Core;
using Janus.Domain.Models.Core.Abstractions;
using Janus.Domain.Models.Core.Aggregate.BudgetPeriods.Enums;

namespace Janus.Domain.Models.Core.Aggregate.BudgetPeriods;

/// <summary>
/// Planned amount for one category within a budget period (M2 B1).
/// </summary>
public sealed class BudgetCategoryAllocation : AggregateRoot<Guid>, ILedgerScoped
{
    private BudgetCategoryAllocation() { }

    /// <inheritdoc />
    public Guid LedgerId { get; private set; }

    /// <summary>
    /// Parent budget period.
    /// </summary>
    public Guid BudgetPeriodId { get; private set; }

    /// <summary>
    /// Ledger transaction category.
    /// </summary>
    public Guid CategoryId { get; private set; }

    /// <summary>
    /// Planned spending cap for the period (functional currency).
    /// </summary>
    public decimal PlannedAmount { get; private set; }

    /// <summary>
    /// ISO 4217 code for <see cref="PlannedAmount"/>.
    /// </summary>
    public string CurrencyCode { get; private set; } = null!;

    /// <summary>
    /// Rollover policy when deriving the next period carry.
    /// </summary>
    public BudgetRolloverPolicy RolloverPolicy { get; private set; }

    /// <summary>
    /// Balance carried in from the prior period after applying its rollover policy.
    /// </summary>
    public decimal RolloverCarryIn { get; private set; }

    /// <summary>
    /// Creates or replaces an allocation row.
    /// </summary>
    public static BudgetCategoryAllocation Create(
        Guid id,
        Guid ledgerId,
        Guid budgetPeriodId,
        Guid categoryId,
        decimal plannedAmount,
        string currencyCode,
        BudgetRolloverPolicy rolloverPolicy = BudgetRolloverPolicy.CarryPositive,
        decimal rolloverCarryIn = 0m,
        ulong? createdBy = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(currencyCode);
        if (plannedAmount < 0m)
            throw new ArgumentOutOfRangeException(nameof(plannedAmount), "Planned amount cannot be negative.");

        return new BudgetCategoryAllocation(id, createdBy)
        {
            LedgerId = ledgerId,
            BudgetPeriodId = budgetPeriodId,
            CategoryId = categoryId,
            PlannedAmount = plannedAmount,
            CurrencyCode = currencyCode.Trim().ToUpperInvariant(),
            RolloverPolicy = rolloverPolicy,
            RolloverCarryIn = rolloverCarryIn,
        };
    }

    /// <summary>
    /// Updates planned amount, policy, and carry-in.
    /// </summary>
    public void Update(
        decimal plannedAmount,
        BudgetRolloverPolicy rolloverPolicy,
        decimal rolloverCarryIn,
        ulong? modifiedBy = null)
    {
        if (plannedAmount < 0m)
            throw new ArgumentOutOfRangeException(nameof(plannedAmount), "Planned amount cannot be negative.");

        PlannedAmount = plannedAmount;
        RolloverPolicy = rolloverPolicy;
        RolloverCarryIn = rolloverCarryIn;
        Touch(modifiedBy);
    }

    private BudgetCategoryAllocation(Guid id, ulong? createdBy) : base(id, createdBy) { }
}