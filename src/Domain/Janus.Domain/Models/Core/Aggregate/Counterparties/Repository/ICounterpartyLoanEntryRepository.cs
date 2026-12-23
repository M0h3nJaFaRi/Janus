using Janus.Domain.Models.Core.Aggregate.Counterparties;

namespace Janus.Domain.Models.Core.Aggregate.Counterparties.Repository;

/// <summary>Persistence port for <see cref="CounterpartyLoanEntry"/> rows.</summary>
public interface ICounterpartyLoanEntryRepository
{
    Task AddAsync(CounterpartyLoanEntry entry, CancellationToken cancellationToken = default);

    Task<CounterpartyLoanEntry?> GetByIdAsync(Guid ledgerId, Guid loanEntryId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<CounterpartyLoanEntry>> ListByCounterpartyAsync(
        Guid ledgerId,
        Guid counterpartyId,
        CancellationToken cancellationToken = default);
}