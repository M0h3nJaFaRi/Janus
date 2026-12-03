using Common.Domain.Core;
using Janus.Domain.Models.Core.Abstractions;

namespace Janus.Domain.Models.Core.Aggregate.BudgetEnvelopes;

/// <summary>
/// Cash assigned to an envelope for a specific budget period (BUD-02).
/// </summary>
public sealed class BudgetEnvelopeFunding : AggregateRoot<Guid>, ILedgerScoped
{
    private BudgetEnvelopeFunding() { }

    /// <inheritdoc />
    public Guid LedgerId { get; private set; }

    /// <summary>Parent budget period.</summary>
    public Guid BudgetPeriodId { get; private set; }

    /// <summary>Target envelope.</summary>
    public Guid BudgetEnvelopeId { get; private set; }

    /// <summary>Assigned amount for the period (functional currency).</summary>
    public decimal AssignedAmount { get; private set; }

    /// <summary>ISO 4217 code for <see cref="AssignedAmount"/>.</summary>
    public string CurrencyCode { get; private set; } = null!;

    /// <summary>
    /// Creates funding for an envelope in a period.
    /// </summary>
    public static BudgetEnvelopeFunding Create(
        Guid id,
        Guid ledgerId,
        Guid budgetPeriodId,
        Guid budgetEnvelopeId,
        decimal assignedAmount,
        string currencyCode,
        ulong? createdBy = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(currencyCode);
        if (assignedAmount < 0m)
            throw new ArgumentOutOfRangeException(nameof(assignedAmount), "Assigned amount cannot be negative.");

        return new BudgetEnvelopeFunding(id, createdBy)
        {
            LedgerId = ledgerId,
            BudgetPeriodId = budgetPeriodId,
            BudgetEnvelopeId = budgetEnvelopeId,
            AssignedAmount = assignedAmount,
            CurrencyCode = currencyCode.Trim().ToUpperInvariant(),
        };
    }

    /// <summary>Updates the assigned amount.</summary>
    public void UpdateAssignedAmount(decimal assignedAmount, ulong? modifiedBy = null)
    {
        if (assignedAmount < 0m)
            throw new ArgumentOutOfRangeException(nameof(assignedAmount), "Assigned amount cannot be negative.");

        AssignedAmount = assignedAmount;
        Touch(modifiedBy);
    }

    /// <summary>Increases assigned amount (payment reserve on credit purchase).</summary>
    public void IncreaseAssignedAmount(decimal delta, ulong? modifiedBy = null)
    {
        if (delta < 0m)
            throw new ArgumentOutOfRangeException(nameof(delta), "Delta cannot be negative.");

        AssignedAmount += delta;
        Touch(modifiedBy);
    }

    private BudgetEnvelopeFunding(Guid id, ulong? createdBy) : base(id, createdBy) { }
}