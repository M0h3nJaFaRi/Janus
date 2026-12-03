using Janus.Domain.Models.Core.Aggregate.LedgerLiabilityProfiles;

namespace Janus.Domain.Models.Core.Aggregate.LedgerLiabilityProfiles.Repository;

/// <summary>Persistence port for LED-12 liability profiles.</summary>
public interface ILedgerLiabilityProfileRepository
{
    Task<LedgerLiabilityProfile?> GetByIdAsync(Guid ledgerId, Guid profileId, CancellationToken cancellationToken = default);

    Task<LedgerLiabilityProfile?> GetByAccountIdAsync(Guid ledgerId, ulong accountId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<LedgerLiabilityProfile>> ListForLedgerAsync(Guid ledgerId, CancellationToken cancellationToken = default);

    Task AddAsync(LedgerLiabilityProfile profile, CancellationToken cancellationToken = default);
}