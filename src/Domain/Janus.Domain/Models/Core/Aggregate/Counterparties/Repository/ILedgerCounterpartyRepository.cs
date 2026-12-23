using Janus.Domain.Models.Core.Aggregate.Counterparties;

namespace Janus.Domain.Models.Core.Aggregate.Counterparties.Repository;

/// <summary>Persistence port for <see cref="LedgerCounterparty"/> rows.</summary>
public interface ILedgerCounterpartyRepository
{
    Task AddAsync(LedgerCounterparty counterparty, CancellationToken cancellationToken = default);

    Task<LedgerCounterparty?> GetByIdAsync(Guid ledgerId, Guid counterpartyId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<LedgerCounterparty>> ListAsync(Guid ledgerId, CancellationToken cancellationToken = default);
}