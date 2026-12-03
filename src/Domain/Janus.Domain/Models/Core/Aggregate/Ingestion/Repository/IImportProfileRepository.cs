using Janus.Domain.Models.Core.Aggregate.Ingestion;

namespace Janus.Domain.Models.Core.Aggregate.Ingestion.Repository;

public interface IImportProfileRepository
{
    Task<ImportProfile?> GetByIdAsync(Guid ledgerId, Guid profileId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ImportProfile>> ListForLedgerAsync(Guid ledgerId, CancellationToken cancellationToken = default);

    Task AddAsync(ImportProfile profile, CancellationToken cancellationToken = default);

    Task<ImportProfile?> GetByIdForUpdateAsync(Guid ledgerId, Guid profileId, CancellationToken cancellationToken = default);
}