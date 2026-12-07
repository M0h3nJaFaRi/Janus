using Common.Domain.Core;
using Common.Domain.Events;
using Janus.Domain.Models.Core.Abstractions;
using Janus.Domain.Models.Core.Aggregate.BudgetEnvelopes.Events;

namespace Janus.Domain.Models.Core.Aggregate.BudgetEnvelopes;

/// <summary>
/// Cash assigned to an envelope for a specific budget period (BUD-02).
/// </summary>
public sealed class BudgetEnvelopeFunding : AggregateRoot<Guid>, ILedgerScoped
{
    /// <summary>EF Core materialization only.</summary>
    private BudgetEnvelopeFunding()
    {
        CurrencyCode = null!;
    }

    private BudgetEnvelopeFunding(Guid id, ulong? createdBy) : base(id, createdBy)
    {
        CurrencyCode = null!;
    }

    /// <inheritdoc />
    public Guid LedgerId { get; private set; }

    /// <summary>Parent budget period.</summary>
    public Guid BudgetPeriodId { get; private set; }

    /// <summary>Target envelope.</summary>
    public Guid BudgetEnvelopeId { get; private set; }

    /// <summary>Assigned amount for the period (functional currency).</summary>
    public decimal AssignedAmount { get; private set; }

    /// <summary>ISO 4217 code for <see cref="AssignedAmount"/>.</summary>
    public string CurrencyCode { get; private set; }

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
        ulong? createdBy = null,
        DateTimeOffset occurredAtUtc = default)
    {
        var at = DomainEventTiming.Resolve(occurredAtUtc);

        var funding = new BudgetEnvelopeFunding(id, createdBy)
            .SetLedgerId(ledgerId)
            .SetBudgetPeriodId(budgetPeriodId)
            .SetBudgetEnvelopeId(budgetEnvelopeId)
            .SetAssignedAmount(assignedAmount)
            .SetCurrencyCode(currencyCode);

        funding.RaiseDomainEvent(new BudgetEnvelopeFundingCreatedEvent(ledgerId, funding.Id, at));
        return funding;
    }

    /// <summary>
    /// Applies editable fields from <paramref name="input"/>.
    /// </summary>
    public void Update(BudgetEnvelopeFunding input, ulong? modifiedBy = null, DateTimeOffset occurredAtUtc = default)
    {
        ArgumentNullException.ThrowIfNull(input);

        if (!HasChanges(input))
            return;

        SetAssignedAmount(input.AssignedAmount);

        Touch(modifiedBy);
        RaiseDomainEvent(new BudgetEnvelopeFundingEditedEvent(LedgerId, Id, DomainEventTiming.Resolve(occurredAtUtc)));
    }

    /// <summary>Soft-deletes envelope funding.</summary>
    public void Delete(ulong? deletedBy = null, DateTimeOffset occurredAtUtc = default)
    {
        MarkAsRemoved(deletedBy);
        RaiseDomainEvent(new BudgetEnvelopeFundingDeletedEvent(LedgerId, Id, DomainEventTiming.Resolve(occurredAtUtc)));
    }

    internal BudgetEnvelopeFunding SetLedgerId(Guid ledgerId)
    {
        LedgerId = ledgerId;
        return this;
    }

    internal BudgetEnvelopeFunding SetBudgetPeriodId(Guid budgetPeriodId)
    {
        BudgetPeriodId = budgetPeriodId;
        return this;
    }

    internal BudgetEnvelopeFunding SetBudgetEnvelopeId(Guid budgetEnvelopeId)
    {
        BudgetEnvelopeId = budgetEnvelopeId;
        return this;
    }

    internal BudgetEnvelopeFunding SetAssignedAmount(decimal assignedAmount)
    {
        if (assignedAmount < 0m)
            throw new ArgumentOutOfRangeException(nameof(assignedAmount), "Assigned amount cannot be negative.");

        AssignedAmount = assignedAmount;
        return this;
    }

    internal BudgetEnvelopeFunding SetCurrencyCode(string currencyCode)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(currencyCode);
        CurrencyCode = currencyCode.Trim().ToUpperInvariant();
        return this;
    }

    internal bool HasChanges(BudgetEnvelopeFunding input) =>
        AssignedAmount != input.AssignedAmount;
}