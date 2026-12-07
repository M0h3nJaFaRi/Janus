using Common.Domain.Core;
using Common.Domain.Events;
using Janus.Domain.Models.Core.Abstractions;
using Janus.Domain.Models.Core.Aggregate.BudgetGoals.Events;

namespace Janus.Domain.Models.Core.Aggregate.BudgetGoals;

/// <summary>
/// Round-up savings settings per ledger (BUD-06).
/// </summary>
public sealed class BudgetRoundUpRule : AggregateRoot<Guid>, ILedgerScoped
{
    /// <summary>EF Core materialization only.</summary>
    private BudgetRoundUpRule() { }

    private BudgetRoundUpRule(Guid id, ulong? createdBy) : base(id, createdBy) { }

    /// <inheritdoc />
    public Guid LedgerId { get; private set; }

    /// <summary>Whether round-up is active.</summary>
    public bool IsEnabled { get; private set; }

    /// <summary>Round purchases up to the next multiple of this increment.</summary>
    public decimal RoundUpIncrement { get; private set; }

    /// <summary>Optional goal receiving spare change allocations.</summary>
    public Guid? DestinationGoalId { get; private set; }

    /// <summary>
    /// Creates default round-up rule (disabled).
    /// </summary>
    public static BudgetRoundUpRule Create(
        Guid id,
        Guid ledgerId,
        bool isEnabled = false,
        decimal roundUpIncrement = 10_000m,
        Guid? destinationGoalId = null,
        ulong? createdBy = null,
        DateTimeOffset occurredAtUtc = default)
    {
        if (id != ledgerId)
            throw new ArgumentException("Round-up rule id must equal ledger id.", nameof(id));

        var at = DomainEventTiming.Resolve(occurredAtUtc);

        var rule = new BudgetRoundUpRule(id, createdBy)
            .SetLedgerId(ledgerId)
            .SetIsEnabled(isEnabled)
            .SetRoundUpIncrement(roundUpIncrement)
            .SetDestinationGoalId(destinationGoalId);

        rule.RaiseDomainEvent(new BudgetRoundUpRuleCreatedEvent(ledgerId, rule.Id, at));
        return rule;
    }

    /// <summary>Applies editable fields from <paramref name="input"/>.</summary>
    public void Update(BudgetRoundUpRule input, ulong? modifiedBy = null, DateTimeOffset occurredAtUtc = default)
    {
        ArgumentNullException.ThrowIfNull(input);

        if (!HasChanges(input))
            return;

        SetIsEnabled(input.IsEnabled);
        SetRoundUpIncrement(input.RoundUpIncrement);
        SetDestinationGoalId(input.DestinationGoalId);

        Touch(modifiedBy);
        RaiseDomainEvent(new BudgetRoundUpRuleEditedEvent(LedgerId, Id, DomainEventTiming.Resolve(occurredAtUtc)));
    }

    /// <summary>Soft-deletes the round-up rule.</summary>
    public void Delete(ulong? deletedBy = null, DateTimeOffset occurredAtUtc = default)
    {
        MarkAsRemoved(deletedBy);
        RaiseDomainEvent(new BudgetRoundUpRuleDeletedEvent(LedgerId, Id, DomainEventTiming.Resolve(occurredAtUtc)));
    }

    internal BudgetRoundUpRule SetLedgerId(Guid ledgerId)
    {
        LedgerId = ledgerId;
        return this;
    }

    internal BudgetRoundUpRule SetIsEnabled(bool isEnabled)
    {
        IsEnabled = isEnabled;
        return this;
    }

    internal BudgetRoundUpRule SetRoundUpIncrement(decimal roundUpIncrement)
    {
        if (roundUpIncrement <= 0m)
            throw new ArgumentOutOfRangeException(nameof(roundUpIncrement));

        RoundUpIncrement = roundUpIncrement;
        return this;
    }

    internal BudgetRoundUpRule SetDestinationGoalId(Guid? destinationGoalId)
    {
        DestinationGoalId = destinationGoalId;
        return this;
    }

    internal bool HasChanges(BudgetRoundUpRule input) =>
        IsEnabled != input.IsEnabled
        || RoundUpIncrement != input.RoundUpIncrement
        || DestinationGoalId != input.DestinationGoalId;
}