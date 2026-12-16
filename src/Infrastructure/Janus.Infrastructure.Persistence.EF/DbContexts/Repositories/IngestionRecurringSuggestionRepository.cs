using Janus.Domain.Models.Core.Aggregate.Ingestion;
using Janus.Domain.Models.Core.Aggregate.Ingestion.Enums;
using Janus.Domain.Models.Core.Aggregate.Ingestion.Repository;
using Microsoft.EntityFrameworkCore;

namespace Janus.Infrastructure.Persistence.EF.DbContexts.Repositories;

internal sealed class IngestionRecurringSuggestionRepository(JanusDbContext dbContext) : IIngestionRecurringSuggestionRepository
{
    public Task<IngestionRecurringSuggestion?> GetByPatternKeyAsync(
        Guid ledgerId,
        string patternKey,
        CancellationToken cancellationToken = default) =>
        dbContext.IngestionRecurringSuggestions.AsNoTracking()
            .FirstOrDefaultAsync(s => s.LedgerId == ledgerId && s.PatternKey == patternKey, cancellationToken);

    public async Task<IReadOnlyList<IngestionRecurringSuggestion>> ListPendingAsync(
        Guid ledgerId,
        CancellationToken cancellationToken = default) =>
        await dbContext.IngestionRecurringSuggestions.AsNoTracking()
            .Where(s => s.LedgerId == ledgerId && s.Status == RecurringSuggestionStatus.Pending)
            .OrderBy(s => s.NextPredictedOn)
            .ThenBy(s => s.Id)
            .ToListAsync(cancellationToken);

    public async Task AddAsync(IngestionRecurringSuggestion suggestion, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(suggestion);
        await dbContext.IngestionRecurringSuggestions.AddAsync(suggestion, cancellationToken).ConfigureAwait(false);
    }

    public Task<IngestionRecurringSuggestion?> GetByIdForUpdateAsync(
        Guid ledgerId,
        Guid suggestionId,
        CancellationToken cancellationToken = default) =>
        dbContext.IngestionRecurringSuggestions
            .FirstOrDefaultAsync(s => s.LedgerId == ledgerId && s.Id == suggestionId, cancellationToken);
}