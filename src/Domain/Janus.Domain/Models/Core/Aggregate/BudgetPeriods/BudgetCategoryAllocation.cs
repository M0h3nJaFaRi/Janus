using Common.Domain.Core;
using Common.Domain.Events;
using Janus.Domain.Models.Core.Abstractions;
using Janus.Domain.Models.Core.Aggregate.BudgetPeriods.Enums;
using Janus.Domain.Models.Core.Aggregate.BudgetPeriods.Events;

namespace Janus.Domain.Models.Core.Aggregate.BudgetPeriods;

/// <summary>
/// Planned amount for one category within a budget period (M2 B1).
/// </summary>
public sealed class BudgetCategoryAllocation : AggregateRoot<Guid>, ILedgerScoped
{
    /// <summary>EF Core materialization only.</summary>
    private BudgetCategoryAllocation()
    {
        CurrencyCode = null!;
    }

    private BudgetCategoryAllocation(Guid id, ulong? createdBy) : base(id, createdBy)
    {
        CurrencyCode = null!;
    }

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
    public string CurrencyCode { get; private set; }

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
        ulong? createdBy = null,
        DateTimeOffset occurredAtUtc = default)
    {
        var at = DomainEventTiming.Resolve(occurredAtUtc);

        var allocation = new BudgetCategoryAllocation(id, createdBy)
            .SetLedgerId(ledgerId)
            .SetBudgetPeriodId(budgetPeriodId)
            .SetCategoryId(categoryId)
            .SetPlannedAmount(plannedAmount)
            .SetCurrencyCode(currencyCode)
            .SetRolloverPolicy(rolloverPolicy)
            .SetRolloverCarryIn(rolloverCarryIn);

        allocation.RaiseDomainEvent(new BudgetCategoryAllocationCreatedEvent(ledgerId, allocation.Id, at));
        return allocation;
    }

    /// <summary>
    /// Applies editable fields from <paramref name="input"/>.
    /// </summary>
    public void Update(BudgetCategoryAllocation input, ulong? modifiedBy = null, DateTimeOffset occurredAtUtc = default)
    {
        ArgumentNullException.ThrowIfNull(input);

        if (!HasChanges(input))
            return;

        SetPlannedAmount(input.PlannedAmount);
        SetRolloverPolicy(input.RolloverPolicy);
        SetRolloverCarryIn(input.RolloverCarryIn);

        Touch(modifiedBy);
        RaiseDomainEvent(new BudgetCategoryAllocationEditedEvent(LedgerId, Id, DomainEventTiming.Resolve(occurredAtUtc)));
    }

    /// <summary>Soft-deletes the allocation.</summary>
    public void Delete(ulong? deletedBy = null, DateTimeOffset occurredAtUtc = default)
    {
        MarkAsRemoved(deletedBy);
        RaiseDomainEvent(new BudgetCategoryAllocationDeletedEvent(LedgerId, Id, DomainEventTiming.Resolve(occurredAtUtc)));
    }

    internal BudgetCategoryAllocation SetLedgerId(Guid ledgerId)
    {
        LedgerId = ledgerId;
        return this;
    }

    internal BudgetCategoryAllocation SetBudgetPeriodId(Guid budgetPeriodId)
    {
        BudgetPeriodId = budgetPeriodId;
        return this;
    }

    internal BudgetCategoryAllocation SetCategoryId(Guid categoryId)
    {
        CategoryId = categoryId;
        return this;
    }

    internal BudgetCategoryAllocation SetPlannedAmount(decimal plannedAmount)
    {
        if (plannedAmount < 0m)
            throw new ArgumentOutOfRangeException(nameof(plannedAmount), "Planned amount cannot be negative.");

        PlannedAmount = plannedAmount;
        return this;
    }

    internal BudgetCategoryAllocation SetCurrencyCode(string currencyCode)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(currencyCode);
        CurrencyCode = currencyCode.Trim().ToUpperInvariant();
        return this;
    }

    internal BudgetCategoryAllocation SetRolloverPolicy(BudgetRolloverPolicy rolloverPolicy)
    {
        RolloverPolicy = rolloverPolicy;
        return this;
    }

    internal BudgetCategoryAllocation SetRolloverCarryIn(decimal rolloverCarryIn)
    {
        RolloverCarryIn = rolloverCarryIn;
        return this;
    }

    internal bool HasChanges(BudgetCategoryAllocation input) =>
        PlannedAmount != input.PlannedAmount
        || RolloverPolicy != input.RolloverPolicy
        || RolloverCarryIn != input.RolloverCarryIn;
}