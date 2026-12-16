namespace Janus.Domain.Models.Core.Aggregate.Ingestion.ValueObjects;

/// <summary>Snapshot of a ledger transaction facade used during rule evaluation.</summary>
public sealed class IngestionRuleEvaluationContext
{
    public IngestionRuleEvaluationContext(
        Guid ledgerId,
        Guid? ledgerTransactionId,
        decimal amount,
        DateOnly occurredOn,
        string? payeeText,
        ulong primaryAccountId,
        ulong counterAccountId,
        IReadOnlyList<Guid> categoryIds,
        IReadOnlyList<Guid> tagIds)
    {
        LedgerId = ledgerId;
        LedgerTransactionId = ledgerTransactionId;
        Amount = amount;
        OccurredOn = occurredOn;
        PayeeText = payeeText;
        PrimaryAccountId = primaryAccountId;
        CounterAccountId = counterAccountId;
        CategoryIds = categoryIds ?? Array.Empty<Guid>();
        TagIds = tagIds ?? Array.Empty<Guid>();
    }

    public Guid LedgerId { get; }

    public Guid? LedgerTransactionId { get; }

    public decimal Amount { get; }

    public DateOnly OccurredOn { get; }

    public string? PayeeText { get; }

    public ulong PrimaryAccountId { get; }

    public ulong CounterAccountId { get; }

    public IReadOnlyList<Guid> CategoryIds { get; }

    public IReadOnlyList<Guid> TagIds { get; }
}