using Janus.Domain.Models.Core.Aggregate.JournalEntries;
using Janus.Domain.Models.Core.Aggregate.JournalEntries.Repository;

namespace Janus.Infrastructure.Persistence.EF.DbContexts.Repositories;

internal sealed class JournalEntryRepository(JanusDbContext dbContext) : IJournalEntryRepository
{
  public async Task AddAsync(JournalEntry entry, CancellationToken cancellationToken = default)
  {
    ArgumentNullException.ThrowIfNull(entry);
    await dbContext.JournalEntries.AddAsync(entry, cancellationToken);
  }
}