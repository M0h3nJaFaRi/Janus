using Common.Domain.Core;
using Common.Domain.Events;
using Janus.Domain.Models.Core.Abstractions;
using Janus.Domain.Models.Core.Aggregate.BudgetGoals.Enums;
using Janus.Domain.Models.Core.Aggregate.BudgetGoals.Events;

namespace Janus.Domain.Models.Core.Aggregate.BudgetGoals;

/// <summary>
/// Reusable goal blueprint for quick setup (BUD-09).
/// </summary>
public sealed class BudgetGoalTemplate : AggregateRoot<Guid>, ILedgerScoped
{
    /// <summary>EF Core materialization only.</summary>
    private BudgetGoalTemplate()
    {
        Name = null!;
    }

    private BudgetGoalTemplate(Guid id, ulong? createdBy) : base(id, createdBy)
    {
        Name = null!;
    }

    /// <inheritdoc />
    public Guid LedgerId { get; private set; }

    /// <summary>Template label.</summary>
    public string Name { get; private set; }

    /// <summary>Default goal kind when instantiated.</summary>
    public BudgetSavingsGoalKind Kind { get; private set; }

    /// <summary>Suggested target amount.</summary>
    public decimal DefaultTargetAmount { get; private set; }

    /// <summary>Default allocation priority.</summary>
    public int DefaultPriority { get; private set; }

    /// <summary>Display order.</summary>
    public int SortOrder { get; private set; }

    /// <summary>
    /// Creates a template.
    /// </summary>
    public static BudgetGoalTemplate Create(
        Guid id,
        Guid ledgerId,
        string name,
        BudgetSavingsGoalKind kind,
        decimal defaultTargetAmount,
        int defaultPriority = 100,
        int sortOrder = 0,
        ulong? createdBy = null,
        DateTimeOffset occurredAtUtc = default)
    {
        var at = DomainEventTiming.Resolve(occurredAtUtc);

        var template = new BudgetGoalTemplate(id, createdBy)
            .SetLedgerId(ledgerId)
            .SetName(name)
            .SetKind(kind)
            .SetDefaultTargetAmount(defaultTargetAmount)
            .SetDefaultPriority(defaultPriority)
            .SetSortOrder(sortOrder);

        template.RaiseDomainEvent(new BudgetGoalTemplateCreatedEvent(ledgerId, template.Id, at));
        return template;
    }

    /// <summary>Applies editable fields from <paramref name="input"/>.</summary>
    public void Update(BudgetGoalTemplate input, ulong? modifiedBy = null, DateTimeOffset occurredAtUtc = default)
    {
        ArgumentNullException.ThrowIfNull(input);

        if (!HasChanges(input))
            return;

        SetName(input.Name);
        SetKind(input.Kind);
        SetDefaultTargetAmount(input.DefaultTargetAmount);
        SetDefaultPriority(input.DefaultPriority);
        SetSortOrder(input.SortOrder);

        Touch(modifiedBy);
        RaiseDomainEvent(new BudgetGoalTemplateEditedEvent(LedgerId, Id, DomainEventTiming.Resolve(occurredAtUtc)));
    }

    /// <summary>Soft-deletes the template.</summary>
    public void Delete(ulong? deletedBy = null, DateTimeOffset occurredAtUtc = default)
    {
        MarkAsRemoved(deletedBy);
        RaiseDomainEvent(new BudgetGoalTemplateDeletedEvent(LedgerId, Id, DomainEventTiming.Resolve(occurredAtUtc)));
    }

    internal BudgetGoalTemplate SetLedgerId(Guid ledgerId)
    {
        LedgerId = ledgerId;
        return this;
    }

    internal BudgetGoalTemplate SetName(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        Name = name.Trim();
        return this;
    }

    internal BudgetGoalTemplate SetKind(BudgetSavingsGoalKind kind)
    {
        Kind = kind;
        return this;
    }

    internal BudgetGoalTemplate SetDefaultTargetAmount(decimal defaultTargetAmount)
    {
        if (defaultTargetAmount < 0m)
            throw new ArgumentOutOfRangeException(nameof(defaultTargetAmount));

        DefaultTargetAmount = defaultTargetAmount;
        return this;
    }

    internal BudgetGoalTemplate SetDefaultPriority(int defaultPriority)
    {
        DefaultPriority = defaultPriority;
        return this;
    }

    internal BudgetGoalTemplate SetSortOrder(int sortOrder)
    {
        SortOrder = sortOrder;
        return this;
    }

    internal bool HasChanges(BudgetGoalTemplate input) =>
        Name != input.Name
        || Kind != input.Kind
        || DefaultTargetAmount != input.DefaultTargetAmount
        || DefaultPriority != input.DefaultPriority
        || SortOrder != input.SortOrder;
}