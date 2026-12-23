using Janus.Domain.Models.Core.Aggregate.PlatformSync;

namespace Janus.Domain.Models.Core.Aggregate.PlatformSync.Repository;

public interface ILedgerSyncCursorRepository
{
    Task<LedgerSyncCursor> GetOrCreateForUpdateAsync(Guid ledgerId, CancellationToken cancellationToken = default);
}