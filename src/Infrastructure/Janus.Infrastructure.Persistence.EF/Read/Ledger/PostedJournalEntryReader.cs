using Janus.Application.Ledgers.Ports;
using Janus.Domain.Models.Core.Aggregate.JournalEntries.Entities;
using Janus.Domain.Models.Core.Aggregate.JournalEntries.Enums;
using Janus.Infrastructure.Persistence.EF.DbContexts;
using Microsoft.EntityFrameworkCore;

namespace Janus.Infrastructure.Persistence.EF.Read.Ledger;

/// <summary>
/// EF read-side loader for posted journal entries (integrity verification).
/// </summary>
public sealed class PostedJournalEntryReader(JanusDbContext db) : IPostedJournalEntryReader
{
    public async Task<IReadOnlyList<PostedJournalEntrySnapshot>> LoadPostedEntriesWithLinesAsync(
        CancellationToken cancellationToken)
    {
        var posted = await db.JournalEntries
            .AsNoTracking()
            .Where(e => e.Status == JournalEntryStatus.Posted)
            .Select(e => new { e.Id, e.LedgerId })
            .ToListAsync(cancellationToken);

        if (posted.Count == 0)
            return [];

        var entryIds = posted.Select(e => e.Id).ToList();

        var lines = await db.JournalLines
            .AsNoTracking()
            .Where(l => entryIds.Contains(l.JournalEntryId))
            .ToListAsync(cancellationToken);

        var linesByEntry = lines
            .GroupBy(l => l.JournalEntryId)
            .ToDictionary(g => g.Key, g => (IReadOnlyList<JournalLine>)g.ToList());

        return posted
            .Select(e => new PostedJournalEntrySnapshot(
                e.Id,
                e.LedgerId,
                linesByEntry.TryGetValue(e.Id, out var entryLines) ? entryLines : []))
            .ToList();
    }
}