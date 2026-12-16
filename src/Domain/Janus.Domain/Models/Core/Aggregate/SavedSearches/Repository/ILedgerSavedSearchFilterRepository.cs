using Janus.Domain.Models.Core.Aggregate.SavedSearches;

namespace Janus.Domain.Models.Core.Aggregate.SavedSearches.Repository;

public interface ILedgerSavedSearchFilterRepository
{
    Task AddAsync(LedgerSavedSearchFilter filter, CancellationToken cancellationToken = default);

    Task<LedgerSavedSearchFilter?> GetByIdAsync(Guid ledgerId, Guid filterId, CancellationToken cancellationToken = default);

    Task<LedgerSavedSearchFilter?> GetByIdForUpdateAsync(Guid ledgerId, Guid filterId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<LedgerSavedSearchFilter>> ListAsync(Guid ledgerId, CancellationToken cancellationToken = default);
}