using Common.Domain.Core;
using Common.Domain.Events;
using Janus.Domain.Models.Core.Abstractions;
using Janus.Domain.Models.Core.Aggregate.BudgetGoals.Events;

namespace Janus.Domain.Models.Core.Aggregate.BudgetGoals;

/// <summary>
/// Cash assigned to a savings goal for a budget period.
/// </summary>
public sealed class BudgetGoalPeriodContribution : AggregateRoot<Guid>, ILedgerScoped
{
    /// <summary>EF Core materialization only.</summary>
    private BudgetGoalPeriodContribution()
    {
        CurrencyCode = null!;
    }

    private BudgetGoalPeriodContribution(Guid id, ulong? createdBy) : base(id, createdBy)
    {
        CurrencyCode = null!;
    }

    /// <inheritdoc />
    public Guid LedgerId { get; private set; }

    /// <summary>Parent budget period.</summary>
    public Guid BudgetPeriodId { get; private set; }

    /// <summary>Target savings goal.</summary>
    public Guid BudgetSavingsGoalId { get; private set; }

    /// <summary>Assigned amount for the period.</summary>
    public decimal AssignedAmount { get; private set; }

    /// <summary>ISO 4217 code.</summary>
    public string CurrencyCode { get; private set; }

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
        ulong? createdBy = null,
        DateTimeOffset occurredAtUtc = default)
    {
        var at = DomainEventTiming.Resolve(occurredAtUtc);

        var contribution = new BudgetGoalPeriodContribution(id, createdBy)
            .SetLedgerId(ledgerId)
            .SetBudgetPeriodId(budgetPeriodId)
            .SetBudgetSavingsGoalId(budgetSavingsGoalId)
            .SetAssignedAmount(assignedAmount)
            .SetCurrencyCode(currencyCode);

        contribution.RaiseDomainEvent(new BudgetGoalPeriodContributionCreatedEvent(ledgerId, contribution.Id, at));
        return contribution;
    }

    /// <summary>Applies editable fields from <paramref name="input"/>.</summary>
    public void Update(BudgetGoalPeriodContribution input, ulong? modifiedBy = null, DateTimeOffset occurredAtUtc = default)
    {
        ArgumentNullException.ThrowIfNull(input);

        if (!HasChanges(input))
            return;

        SetAssignedAmount(input.AssignedAmount);

        Touch(modifiedBy);
        RaiseDomainEvent(new BudgetGoalPeriodContributionEditedEvent(LedgerId, Id, DomainEventTiming.Resolve(occurredAtUtc)));
    }

    /// <summary>Soft-deletes the contribution row.</summary>
    public void Delete(ulong? deletedBy = null, DateTimeOffset occurredAtUtc = default)
    {
        MarkAsRemoved(deletedBy);
        RaiseDomainEvent(new BudgetGoalPeriodContributionDeletedEvent(LedgerId, Id, DomainEventTiming.Resolve(occurredAtUtc)));
    }

    internal BudgetGoalPeriodContribution SetLedgerId(Guid ledgerId)
    {
        LedgerId = ledgerId;
        return this;
    }

    internal BudgetGoalPeriodContribution SetBudgetPeriodId(Guid budgetPeriodId)
    {
        BudgetPeriodId = budgetPeriodId;
        return this;
    }

    internal BudgetGoalPeriodContribution SetBudgetSavingsGoalId(Guid budgetSavingsGoalId)
    {
        BudgetSavingsGoalId = budgetSavingsGoalId;
        return this;
    }

    internal BudgetGoalPeriodContribution SetAssignedAmount(decimal assignedAmount)
    {
        if (assignedAmount < 0m)
            throw new ArgumentOutOfRangeException(nameof(assignedAmount));

        AssignedAmount = assignedAmount;
        return this;
    }

    internal BudgetGoalPeriodContribution SetCurrencyCode(string currencyCode)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(currencyCode);
        CurrencyCode = currencyCode.Trim().ToUpperInvariant();
        return this;
    }

    internal bool HasChanges(BudgetGoalPeriodContribution input) =>
        AssignedAmount != input.AssignedAmount;
}