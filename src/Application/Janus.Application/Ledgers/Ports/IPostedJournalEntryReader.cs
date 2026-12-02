using Janus.Domain.Models.Core.Aggregate.JournalEntries.Entities;

namespace Janus.Application.Ledgers.Ports;

/// <summary>
/// Read-side access to posted journal entries and their lines for integrity checks.
/// </summary>
public interface IPostedJournalEntryReader
{
    /// <summary>
    /// Loads every posted entry with its lines (cross-ledger; scheduler scope).
    /// </summary>
    Task<IReadOnlyList<PostedJournalEntrySnapshot>> LoadPostedEntriesWithLinesAsync(CancellationToken cancellationToken);
}

/// <summary>
/// Posted entry identity plus materialized lines for domain validation.
/// </summary>
public sealed record PostedJournalEntrySnapshot(
    Guid JournalEntryId,
    Guid LedgerId,
    IReadOnlyList<JournalLine> Lines);