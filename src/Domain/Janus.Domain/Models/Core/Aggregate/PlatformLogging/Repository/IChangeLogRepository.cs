using Janus.Domain.Models.Core.Aggregate.PlatformLogging.Entities;

namespace Janus.Domain.Models.Core.Aggregate.PlatformLogging.Repository;

public interface IChangeLogRepository
{
    Task<ulong> GetLatestSeqAsync(Guid ledgerId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ChangeLog>> ListAfterSeqAsync(
        Guid ledgerId,
        ulong afterSeq,
        int take,
        CancellationToken cancellationToken = default);
}