using Janus.Domain.Models.Core.Aggregate.LedgerTransactions.Enums;

namespace Janus.Domain.Models.Core.Aggregate.LedgerTransactions.ValueObjects;

/// <summary>Declarative ledger transaction search criteria (LED-16).</summary>
public sealed class LedgerTransactionSearchSpec
{
    public DateOnly? OccurredOnFrom { get; init; }

    public DateOnly? OccurredOnTo { get; init; }

    public decimal? AmountMin { get; init; }

    public decimal? AmountMax { get; init; }

    public IReadOnlyList<LedgerTransactionKind> Kinds { get; init; } = [];

    public IReadOnlyList<ulong> PrimaryAccountIds { get; init; } = [];

    public Guid? CategoryId { get; init; }

    public Guid? TagId { get; init; }

    public string? MemoContains { get; init; }

    public void Validate()
    {
        if (OccurredOnFrom is { } from && OccurredOnTo is { } to && from > to)
            throw new ArgumentException("OccurredOnFrom must be on or before OccurredOnTo.");

        if (AmountMin is { } min && AmountMax is { } max && min > max)
            throw new ArgumentException("AmountMin must be less than or equal to AmountMax.");

        if (AmountMin is < 0)
            throw new ArgumentOutOfRangeException(nameof(AmountMin));

        if (AmountMax is < 0)
            throw new ArgumentOutOfRangeException(nameof(AmountMax));
    }
}