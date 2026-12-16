using Janus.Domain.Models.Core.Aggregate.BulkEdits;

namespace Janus.Domain.Models.Core.Aggregate.BulkEdits.Repository;

public interface ILedgerBulkEditSessionRepository
{
    Task AddAsync(LedgerBulkEditSession session, CancellationToken cancellationToken = default);

    Task<LedgerBulkEditSession?> GetByIdempotencyAsync(Guid ledgerId, Guid idempotencyId, CancellationToken cancellationToken = default);

    Task<LedgerBulkEditSession?> GetByIdForUpdateAsync(Guid ledgerId, Guid sessionId, CancellationToken cancellationToken = default);
}