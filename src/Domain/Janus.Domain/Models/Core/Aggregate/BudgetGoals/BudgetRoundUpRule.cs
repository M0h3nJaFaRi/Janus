using Common.Domain.Core;
using Janus.Domain.Models.Core.Abstractions;

namespace Janus.Domain.Models.Core.Aggregate.BudgetGoals;

/// <summary>
/// Round-up savings settings per ledger (BUD-06).
/// </summary>
public sealed class BudgetRoundUpRule : AggregateRoot<Guid>, ILedgerScoped
{
    private BudgetRoundUpRule() { }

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
        ulong? createdBy = null)
    {
        if (id != ledgerId)
            throw new ArgumentException("Round-up rule id must equal ledger id.", nameof(id));

        if (roundUpIncrement <= 0m)
            throw new ArgumentOutOfRangeException(nameof(roundUpIncrement));

        return new BudgetRoundUpRule(id, createdBy)
        {
            LedgerId = ledgerId,
            IsEnabled = isEnabled,
            RoundUpIncrement = roundUpIncrement,
            DestinationGoalId = destinationGoalId,
        };
    }

    /// <summary>Updates round-up settings.</summary>
    public void Update(bool isEnabled, decimal roundUpIncrement, Guid? destinationGoalId, ulong? modifiedBy = null)
    {
        if (roundUpIncrement <= 0m)
            throw new ArgumentOutOfRangeException(nameof(roundUpIncrement));

        IsEnabled = isEnabled;
        RoundUpIncrement = roundUpIncrement;
        DestinationGoalId = destinationGoalId;
        Touch(modifiedBy);
    }

    private BudgetRoundUpRule(Guid id, ulong? createdBy) : base(id, createdBy) { }
}