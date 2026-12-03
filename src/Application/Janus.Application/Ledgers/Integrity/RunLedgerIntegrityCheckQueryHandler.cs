using Common.Application.Cqrs.Abstractions.Queries.Handler;
using Janus.Application.Contracts.Ledgers.Integrity;
using Janus.Application.Ledgers.Ports;
using Janus.Domain.Models.Core.Aggregate.JournalEntries;

namespace Janus.Application.Ledgers.Integrity;

/// <summary>
/// Runs domain balance rules over every posted journal entry in persistence.
/// </summary>
public sealed class RunLedgerIntegrityCheckQueryHandler(IPostedJournalEntryReader reader)
    : IQueryHandler<RunLedgerIntegrityCheckQuery, LedgerIntegrityCheckResult>
{
    public async Task<LedgerIntegrityCheckResult> HandleAsync(
        RunLedgerIntegrityCheckQuery query,
        CancellationToken cancellationToken = default)
    {
        var entries = await reader.LoadPostedEntriesWithLinesAsync(cancellationToken);
        var violations = new List<LedgerIntegrityViolation>();

        foreach (var entry in entries)
        {
            var evaluation = JournalEntryBalance.Evaluate(entry.Lines);
            if (evaluation.IsBalanced)
                continue;

            violations.Add(new LedgerIntegrityViolation(
                entry.LedgerId,
                entry.JournalEntryId,
                evaluation.ViolationCode!,
                evaluation.Message!));
        }

        return new LedgerIntegrityCheckResult(entries.Count, violations.Count, violations);
    }
}