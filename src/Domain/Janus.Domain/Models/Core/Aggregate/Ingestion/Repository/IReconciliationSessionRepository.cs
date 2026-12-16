using Janus.Domain.Models.Core.Aggregate.Ingestion;

namespace Janus.Domain.Models.Core.Aggregate.Ingestion.Repository;

public interface IReconciliationSessionRepository
{
    Task<ReconciliationSession?> GetByIdAsync(Guid ledgerId, Guid sessionId, CancellationToken cancellationToken = default);

    Task<ReconciliationSession?> GetByIdForUpdateAsync(Guid ledgerId, Guid sessionId, CancellationToken cancellationToken = default);

    Task AddAsync(ReconciliationSession session, CancellationToken cancellationToken = default);
}