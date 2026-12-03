using Janus.Domain.Models.Core.Aggregate.JournalEntries;

namespace Janus.Domain.Models.Core.Aggregate.JournalEntries.Repository;

/// <summary>
/// Journal entry persistence port.
/// </summary>
public interface IJournalEntryRepository
{
  Task AddAsync(JournalEntry entry, CancellationToken cancellationToken = default);
}