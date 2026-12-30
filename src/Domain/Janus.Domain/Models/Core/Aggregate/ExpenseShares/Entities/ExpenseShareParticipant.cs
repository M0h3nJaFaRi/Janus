using Common.Domain.Core;
using Janus.Domain.Models.Core.ValueObjects;

namespace Janus.Domain.Models.Core.Aggregate.ExpenseShares.Entities;

/// <summary>Participant slice of a shared expense (CPT-04).</summary>
public sealed class ExpenseShareParticipant : Entity<Guid>
{
    private ExpenseShareParticipant() { }

    public Guid ExpenseShareId { get; private set; }

    public Guid CounterpartyId { get; private set; }

    public int ShareNumerator { get; private set; }

    public int ShareDenominator { get; private set; }

    public Money OwedAmount { get; private set; } = null!;

    public static ExpenseShareParticipant Create(
        Guid id,
        Guid expenseShareId,
        Guid counterpartyId,
        int shareNumerator,
        int shareDenominator,
        Money owedAmount) =>
        new(id)
        {
            ExpenseShareId = expenseShareId,
            CounterpartyId = counterpartyId,
            ShareNumerator = shareNumerator,
            ShareDenominator = shareDenominator,
            OwedAmount = owedAmount,
        };

    private ExpenseShareParticipant(Guid id) : base(id) { }
}