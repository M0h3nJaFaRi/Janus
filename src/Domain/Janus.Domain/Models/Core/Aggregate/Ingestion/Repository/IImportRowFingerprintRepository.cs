using Janus.Domain.Models.Core.Aggregate.Ingestion;

namespace Janus.Domain.Models.Core.Aggregate.Ingestion.Repository;

public interface IImportRowFingerprintRepository
{
    Task<ImportRowFingerprint?> GetByHashAsync(Guid ledgerId, string contentHash, CancellationToken cancellationToken = default);

    Task AddAsync(ImportRowFingerprint fingerprint, CancellationToken cancellationToken = default);
}