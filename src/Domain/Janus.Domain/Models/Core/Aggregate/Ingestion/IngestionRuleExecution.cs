using Common.Domain.Core;
using Janus.Domain.Models.Core.Abstractions;
using Janus.Domain.Models.Core.Aggregate.Ingestion.Enums;

namespace Janus.Domain.Models.Core.Aggregate.Ingestion;

/// <summary>Append-only rule execution row (ING-03). Apply mode persists; dry-run uses response DTO only in B2.</summary>
public sealed class IngestionRuleExecution : AggregateRoot<Guid>, ILedgerScoped
{
    private IngestionRuleExecution()
    {
        OutcomeJson = null!;
        CorrelationId = null!;
    }

    /// <inheritdoc />
    public Guid LedgerId { get; private set; }

    public Guid RuleId { get; private set; }

    public IngestionRuleTargetKind TargetKind { get; private set; }

    public Guid TargetId { get; private set; }

    public DateTimeOffset AppliedAtUtc { get; private set; }

    public bool DryRun { get; private set; }

    public string OutcomeJson { get; private set; }

    public string CorrelationId { get; private set; }

    /// <summary>Creates a execution log stub row (apply path in a later batch).</summary>
    public static IngestionRuleExecution Create(
        Guid id,
        Guid ledgerId,
        Guid ruleId,
        IngestionRuleTargetKind targetKind,
        Guid targetId,
        DateTimeOffset appliedAtUtc,
        bool dryRun,
        string outcomeJson,
        string correlationId,
        ulong? createdBy = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(outcomeJson);
        ArgumentException.ThrowIfNullOrWhiteSpace(correlationId);

        return new IngestionRuleExecution(id, createdBy)
        {
            LedgerId = ledgerId,
            RuleId = ruleId,
            TargetKind = targetKind,
            TargetId = targetId,
            AppliedAtUtc = appliedAtUtc,
            DryRun = dryRun,
            OutcomeJson = outcomeJson.Trim(),
            CorrelationId = correlationId.Trim(),
        };
    }

    private IngestionRuleExecution(Guid id, ulong? createdBy) : base(id, createdBy)
    {
        OutcomeJson = null!;
        CorrelationId = null!;
    }
}