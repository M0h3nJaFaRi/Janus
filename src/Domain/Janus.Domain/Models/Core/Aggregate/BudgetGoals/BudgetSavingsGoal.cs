using Common.Domain.Core;
using Common.Domain.Events;
using Janus.Domain.Models.Core.Abstractions;
using Janus.Domain.Models.Core.Aggregate.BudgetGoals.Enums;
using Janus.Domain.Models.Core.Aggregate.BudgetGoals.Events;

namespace Janus.Domain.Models.Core.Aggregate.BudgetGoals;

/// <summary>
/// Ledger savings goal (BUD-04, BUD-05, BUD-08).
/// </summary>
public sealed class BudgetSavingsGoal : AggregateRoot<Guid>, ILedgerScoped
{
    /// <summary>EF Core materialization only.</summary>
    private BudgetSavingsGoal()
    {
        Name = null!;
        CurrencyCode = null!;
    }

    private BudgetSavingsGoal(Guid id, ulong? createdBy) : base(id, createdBy)
    {
        Name = null!;
        CurrencyCode = null!;
    }

    /// <inheritdoc />
    public Guid LedgerId { get; private set; }

    /// <summary>Goal classification.</summary>
    public BudgetSavingsGoalKind Kind { get; private set; }

    /// <summary>Display name.</summary>
    public string Name { get; private set; }

    /// <summary>Target balance.</summary>
    public decimal TargetAmount { get; private set; }

    /// <summary>Amount saved toward the target (allocation layer, not journal).</summary>
    public decimal SavedAmount { get; private set; }

    /// <summary>ISO 4217 code.</summary>
    public string CurrencyCode { get; private set; }

    /// <summary>Optional target date for sinking funds.</summary>
    public DateOnly? TargetDate { get; private set; }

    /// <summary>Lower value is higher priority (BUD-09).</summary>
    public int Priority { get; private set; }

    /// <summary>Tie-break within the same priority.</summary>
    public int SortOrder { get; private set; }

    /// <summary>Optional cap per allocation pass.</summary>
    public decimal? MonthlyContributionCap { get; private set; }

    /// <summary>Source template when created from a template.</summary>
    public Guid? GoalTemplateId { get; private set; }

    /// <summary>
    /// Creates a savings goal.
    /// </summary>
    public static BudgetSavingsGoal Create(
        Guid id,
        Guid ledgerId,
        BudgetSavingsGoalKind kind,
        string name,
        decimal targetAmount,
        string currencyCode,
        decimal savedAmount = 0m,
        DateOnly? targetDate = null,
        int priority = 100,
        int sortOrder = 0,
        decimal? monthlyContributionCap = null,
        Guid? goalTemplateId = null,
        ulong? createdBy = null,
        DateTimeOffset occurredAtUtc = default)
    {
        ValidateSinkingFundTargetDate(kind, targetDate);

        var at = DomainEventTiming.Resolve(occurredAtUtc);

        var goal = new BudgetSavingsGoal(id, createdBy)
            .SetLedgerId(ledgerId)
            .SetKind(kind)
            .SetName(name)
            .SetTargetAmount(targetAmount)
            .SetSavedAmount(savedAmount)
            .SetCurrencyCode(currencyCode)
            .SetTargetDate(targetDate)
            .SetPriority(priority)
            .SetSortOrder(sortOrder)
            .SetMonthlyContributionCap(monthlyContributionCap)
            .SetGoalTemplateId(goalTemplateId);

        goal.RaiseDomainEvent(new BudgetSavingsGoalCreatedEvent(ledgerId, goal.Id, at));
        return goal;
    }

    /// <summary>Applies editable fields from <paramref name="input"/>.</summary>
    public void Update(BudgetSavingsGoal input, ulong? modifiedBy = null, DateTimeOffset occurredAtUtc = default)
    {
        ArgumentNullException.ThrowIfNull(input);

        ValidateSinkingFundTargetDate(Kind, input.TargetDate);

        if (!HasChanges(input))
            return;

        SetName(input.Name);
        SetTargetAmount(input.TargetAmount);
        SetSavedAmount(input.SavedAmount);
        SetTargetDate(input.TargetDate);
        SetPriority(input.Priority);
        SetSortOrder(input.SortOrder);
        SetMonthlyContributionCap(input.MonthlyContributionCap);

        Touch(modifiedBy);
        RaiseDomainEvent(new BudgetSavingsGoalEditedEvent(LedgerId, Id, DomainEventTiming.Resolve(occurredAtUtc)));
    }

    /// <summary>Remaining amount until target is met.</summary>
    public decimal RemainingToTarget => Math.Max(0m, TargetAmount - SavedAmount);

    /// <summary>Soft-deletes the goal.</summary>
    public void Delete(ulong? deletedBy = null, DateTimeOffset occurredAtUtc = default)
    {
        MarkAsRemoved(deletedBy);
        RaiseDomainEvent(new BudgetSavingsGoalDeletedEvent(LedgerId, Id, DomainEventTiming.Resolve(occurredAtUtc)));
    }

    private static void ValidateSinkingFundTargetDate(BudgetSavingsGoalKind kind, DateOnly? targetDate)
    {
        if (kind == BudgetSavingsGoalKind.SinkingFund && targetDate is null)
            throw new ArgumentException("Sinking fund goals require a target date.", nameof(targetDate));
    }

    internal BudgetSavingsGoal SetLedgerId(Guid ledgerId)
    {
        LedgerId = ledgerId;
        return this;
    }

    internal BudgetSavingsGoal SetKind(BudgetSavingsGoalKind kind)
    {
        Kind = kind;
        return this;
    }

    internal BudgetSavingsGoal SetName(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        Name = name.Trim();
        return this;
    }

    internal BudgetSavingsGoal SetTargetAmount(decimal targetAmount)
    {
        if (targetAmount < 0m)
            throw new ArgumentOutOfRangeException(nameof(targetAmount));

        TargetAmount = targetAmount;
        return this;
    }

    internal BudgetSavingsGoal SetSavedAmount(decimal savedAmount)
    {
        if (savedAmount < 0m)
            throw new ArgumentOutOfRangeException(nameof(savedAmount));

        SavedAmount = savedAmount;
        return this;
    }

    internal BudgetSavingsGoal SetCurrencyCode(string currencyCode)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(currencyCode);
        CurrencyCode = currencyCode.Trim().ToUpperInvariant();
        return this;
    }

    internal BudgetSavingsGoal SetTargetDate(DateOnly? targetDate)
    {
        TargetDate = targetDate;
        return this;
    }

    internal BudgetSavingsGoal SetPriority(int priority)
    {
        Priority = priority;
        return this;
    }

    internal BudgetSavingsGoal SetSortOrder(int sortOrder)
    {
        SortOrder = sortOrder;
        return this;
    }

    internal BudgetSavingsGoal SetMonthlyContributionCap(decimal? monthlyContributionCap)
    {
        MonthlyContributionCap = monthlyContributionCap;
        return this;
    }

    internal BudgetSavingsGoal SetGoalTemplateId(Guid? goalTemplateId)
    {
        GoalTemplateId = goalTemplateId;
        return this;
    }

    internal bool HasChanges(BudgetSavingsGoal input) =>
        Name != input.Name
        || TargetAmount != input.TargetAmount
        || SavedAmount != input.SavedAmount
        || TargetDate != input.TargetDate
        || Priority != input.Priority
        || SortOrder != input.SortOrder
        || MonthlyContributionCap != input.MonthlyContributionCap;
}