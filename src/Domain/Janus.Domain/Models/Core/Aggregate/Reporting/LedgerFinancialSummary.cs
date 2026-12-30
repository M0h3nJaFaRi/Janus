using Common.Domain.Core;
using Common.Domain.Events;
using Janus.Domain.Models.Core.Abstractions;
using Janus.Domain.Models.Core.Aggregate.Reporting.Enums;
using Janus.Domain.Models.Core.Aggregate.Reporting.Events;

namespace Janus.Domain.Models.Core.Aggregate.Reporting;

/// <summary>Idempotent stored summary payload for a ledger period (RPT-11).</summary>
public sealed class LedgerFinancialSummary : AggregateRoot<Guid>, ILedgerScoped
{
    private LedgerFinancialSummary() { }

    public Guid LedgerId { get; private set; }

    public FinancialSummaryPeriodKind PeriodKind { get; private set; }

    public DateOnly PeriodStartOn { get; private set; }

    public DateOnly PeriodEndOn { get; private set; }

    /// <summary>Structured JSON for client rendering.</summary>
    public string PayloadJson { get; private set; } = null!;

    public DateTimeOffset GeneratedAtUtc { get; private set; }

    public static LedgerFinancialSummary Create(
        Guid id,
        Guid ledgerId,
        FinancialSummaryPeriodKind periodKind,
        DateOnly periodStartOn,
        DateOnly periodEndOn,
        string payloadJson,
        DateTimeOffset generatedAtUtc,
        ulong? createdBy = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(payloadJson);
        if (periodEndOn < periodStartOn)
            throw new InvalidOperationException("Summary period end cannot precede start.");

        var row = new LedgerFinancialSummary(id, createdBy)
        {
            LedgerId = ledgerId,
            PeriodKind = periodKind,
            PeriodStartOn = periodStartOn,
            PeriodEndOn = periodEndOn,
            PayloadJson = payloadJson,
            GeneratedAtUtc = generatedAtUtc,
        };

        row.RaiseDomainEvent(new LedgerFinancialSummaryCreatedEvent(ledgerId, id, generatedAtUtc));
        return row;
    }

    private LedgerFinancialSummary(Guid id, ulong? createdBy) : base(id, createdBy) { }
}