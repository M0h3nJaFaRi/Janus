using Janus.Domain.Models.Core.Aggregate.Ledgers.Entities;

namespace Janus.Domain.Models.Core.Aggregate.Ledgers.Repository;

/// <summary>
/// Persistence port for <see cref="LedgerMember"/> rows.
/// </summary>
public interface ILedgerMemberRepository
{
    Task AddAsync(LedgerMember member, CancellationToken cancellationToken = default);

    Task<LedgerMember?> GetByIdAsync(Guid memberId, CancellationToken cancellationToken = default);

    Task<LedgerMember?> GetByUserAndLedgerAsync(Guid userId, Guid ledgerId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<LedgerMember>> ListByLedgerAsync(Guid ledgerId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Guid>> ListLedgerIdsForUserAsync(Guid userId, CancellationToken cancellationToken = default);
}