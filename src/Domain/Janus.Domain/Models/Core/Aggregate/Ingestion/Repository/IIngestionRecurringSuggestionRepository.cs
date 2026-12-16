using Janus.Domain.Models.Core.Aggregate.Ingestion;

namespace Janus.Domain.Models.Core.Aggregate.Ingestion.Repository;

public interface IIngestionRecurringSuggestionRepository
{
    Task<IngestionRecurringSuggestion?> GetByPatternKeyAsync(Guid ledgerId, string patternKey, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<IngestionRecurringSuggestion>> ListPendingAsync(Guid ledgerId, CancellationToken cancellationToken = default);

    Task AddAsync(IngestionRecurringSuggestion suggestion, CancellationToken cancellationToken = default);

    Task<IngestionRecurringSuggestion?> GetByIdForUpdateAsync(Guid ledgerId, Guid suggestionId, CancellationToken cancellationToken = default);
}