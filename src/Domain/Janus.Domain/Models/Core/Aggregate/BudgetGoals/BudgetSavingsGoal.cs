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
    private BudgetSavingsGoal() { }

    /// <inheritdoc />
    public Guid LedgerId { get; private set; }

    /// <summary>Goal classification.</summary>
    public BudgetSavingsGoalKind Kind { get; private set; }

    /// <summary>Display name.</summary>
    public string Name { get; private set; } = null!;

    /// <summary>Target balance.</summary>
    public decimal TargetAmount { get; private set; }

    /// <summary>Amount saved toward the target (allocation layer, not journal).</summary>
    public decimal SavedAmount { get; private set; }

    /// <summary>ISO 4217 code.</summary>
    public string CurrencyCode { get; private set; } = null!;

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
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentException.ThrowIfNullOrWhiteSpace(currencyCode);
        if (targetAmount < 0m || savedAmount < 0m)
            throw new ArgumentOutOfRangeException(nameof(targetAmount));

        if (kind == BudgetSavingsGoalKind.SinkingFund && targetDate is null)
            throw new ArgumentException("Sinking fund goals require a target date.", nameof(targetDate));

        var at = DomainEventTiming.Resolve(occurredAtUtc);
        var goal = new BudgetSavingsGoal(id, createdBy)
        {
            LedgerId = ledgerId,
            Kind = kind,
            Name = name.Trim(),
            TargetAmount = targetAmount,
            SavedAmount = savedAmount,
            CurrencyCode = currencyCode.Trim().ToUpperInvariant(),
            TargetDate = targetDate,
            Priority = priority,
            SortOrder = sortOrder,
            MonthlyContributionCap = monthlyContributionCap,
            GoalTemplateId = goalTemplateId,
        };

        goal.RaiseDomainEvent(new BudgetSavingsGoalCreatedEvent(ledgerId, goal.Id, at));
        return goal;
    }

    /// <summary>Updates editable fields.</summary>
    public void Update(
        string name,
        decimal targetAmount,
        DateOnly? targetDate,
        int priority,
        int sortOrder,
        decimal? monthlyContributionCap,
        ulong? modifiedBy = null,
        DateTimeOffset occurredAtUtc = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        if (targetAmount < 0m)
            throw new ArgumentOutOfRangeException(nameof(targetAmount));

        if (Kind == BudgetSavingsGoalKind.SinkingFund && targetDate is null)
            throw new ArgumentException("Sinking fund goals require a target date.");

        Name = name.Trim();
        TargetAmount = targetAmount;
        TargetDate = targetDate;
        Priority = priority;
        SortOrder = sortOrder;
        MonthlyContributionCap = monthlyContributionCap;
        Touch(modifiedBy);

        var at = DomainEventTiming.Resolve(occurredAtUtc);
        RaiseDomainEvent(new BudgetSavingsGoalEditedEvent(LedgerId, Id, at));
    }

    /// <summary>Adjusts saved balance (contributions or withdrawals).</summary>
    public void SetSavedAmount(decimal savedAmount, ulong? modifiedBy = null)
    {
        if (savedAmount < 0m)
            throw new ArgumentOutOfRangeException(nameof(savedAmount));

        SavedAmount = savedAmount;
        Touch(modifiedBy);
    }

    /// <summary>Remaining amount until target is met.</summary>
    public decimal RemainingToTarget => Math.Max(0m, TargetAmount - SavedAmount);

    /// <summary>Soft-deletes the goal.</summary>
    public void Delete(ulong? deletedBy = null, DateTimeOffset occurredAtUtc = default)
    {
        MarkAsRemoved(deletedBy);
        var at = DomainEventTiming.Resolve(occurredAtUtc);
        RaiseDomainEvent(new BudgetSavingsGoalDeletedEvent(LedgerId, Id, at));
    }

    private BudgetSavingsGoal(Guid id, ulong? createdBy) : base(id, createdBy) { }
}