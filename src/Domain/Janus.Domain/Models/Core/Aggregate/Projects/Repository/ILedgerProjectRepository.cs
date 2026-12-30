using Janus.Domain.Models.Core.Aggregate.Projects;

namespace Janus.Domain.Models.Core.Aggregate.Projects.Repository;

public interface ILedgerProjectRepository
{
    Task AddAsync(LedgerProject project, CancellationToken cancellationToken = default);

    Task<LedgerProject?> GetByIdAsync(Guid ledgerId, Guid projectId, CancellationToken cancellationToken = default);

    Task<LedgerProject?> GetByIdForUpdateAsync(Guid ledgerId, Guid projectId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<LedgerProject>> ListAsync(Guid ledgerId, bool includeArchived, CancellationToken cancellationToken = default);
}