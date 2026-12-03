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
    private BudgetGoalTemplate() { }

    /// <inheritdoc />
    public Guid LedgerId { get; private set; }

    /// <summary>Template label.</summary>
    public string Name { get; private set; } = null!;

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
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        if (defaultTargetAmount < 0m)
            throw new ArgumentOutOfRangeException(nameof(defaultTargetAmount));

        var at = DomainEventTiming.Resolve(occurredAtUtc);
        var template = new BudgetGoalTemplate(id, createdBy)
        {
            LedgerId = ledgerId,
            Name = name.Trim(),
            Kind = kind,
            DefaultTargetAmount = defaultTargetAmount,
            DefaultPriority = defaultPriority,
            SortOrder = sortOrder,
        };

        template.RaiseDomainEvent(new BudgetGoalTemplateCreatedEvent(ledgerId, template.Id, at));
        return template;
    }

    /// <summary>Updates template defaults.</summary>
    public void Update(
        string name,
        BudgetSavingsGoalKind kind,
        decimal defaultTargetAmount,
        int defaultPriority,
        int sortOrder,
        ulong? modifiedBy = null,
        DateTimeOffset occurredAtUtc = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        if (defaultTargetAmount < 0m)
            throw new ArgumentOutOfRangeException(nameof(defaultTargetAmount));

        Name = name.Trim();
        Kind = kind;
        DefaultTargetAmount = defaultTargetAmount;
        DefaultPriority = defaultPriority;
        SortOrder = sortOrder;
        Touch(modifiedBy);

        var at = DomainEventTiming.Resolve(occurredAtUtc);
        RaiseDomainEvent(new BudgetGoalTemplateEditedEvent(LedgerId, Id, at));
    }

    /// <summary>Soft-deletes the template.</summary>
    public void Delete(ulong? deletedBy = null, DateTimeOffset occurredAtUtc = default)
    {
        MarkAsRemoved(deletedBy);
        var at = DomainEventTiming.Resolve(occurredAtUtc);
        RaiseDomainEvent(new BudgetGoalTemplateDeletedEvent(LedgerId, Id, at));
    }

    private BudgetGoalTemplate(Guid id, ulong? createdBy) : base(id, createdBy) { }
}