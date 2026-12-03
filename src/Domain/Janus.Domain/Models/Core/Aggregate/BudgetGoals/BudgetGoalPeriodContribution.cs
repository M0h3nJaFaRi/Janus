using Common.Domain.Core;
using Janus.Domain.Models.Core.Abstractions;

namespace Janus.Domain.Models.Core.Aggregate.BudgetGoals;

/// <summary>
/// Cash assigned to a savings goal for a budget period.
/// </summary>
public sealed class BudgetGoalPeriodContribution : AggregateRoot<Guid>, ILedgerScoped
{
    private BudgetGoalPeriodContribution() { }

    /// <inheritdoc />
    public Guid LedgerId { get; private set; }

    /// <summary>Parent budget period.</summary>
    public Guid BudgetPeriodId { get; private set; }

    /// <summary>Target savings goal.</summary>
    public Guid BudgetSavingsGoalId { get; private set; }

    /// <summary>Assigned amount for the period.</summary>
    public decimal AssignedAmount { get; private set; }

    /// <summary>ISO 4217 code.</summary>
    public string CurrencyCode { get; private set; } = null!;

    /// <summary>
    /// Creates a period contribution row.
    /// </summary>
    public static BudgetGoalPeriodContribution Create(
        Guid id,
        Guid ledgerId,
        Guid budgetPeriodId,
        Guid budgetSavingsGoalId,
        decimal assignedAmount,
        string currencyCode,
        ulong? createdBy = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(currencyCode);
        if (assignedAmount < 0m)
            throw new ArgumentOutOfRangeException(nameof(assignedAmount));

        return new BudgetGoalPeriodContribution(id, createdBy)
        {
            LedgerId = ledgerId,
            BudgetPeriodId = budgetPeriodId,
            BudgetSavingsGoalId = budgetSavingsGoalId,
            AssignedAmount = assignedAmount,
            CurrencyCode = currencyCode.Trim().ToUpperInvariant(),
        };
    }

    /// <summary>Updates the assigned amount.</summary>
    public void UpdateAssignedAmount(decimal assignedAmount, ulong? modifiedBy = null)
    {
        if (assignedAmount < 0m)
            throw new ArgumentOutOfRangeException(nameof(assignedAmount));

        AssignedAmount = assignedAmount;
        Touch(modifiedBy);
    }

    private BudgetGoalPeriodContribution(Guid id, ulong? createdBy) : base(id, createdBy) { }
}