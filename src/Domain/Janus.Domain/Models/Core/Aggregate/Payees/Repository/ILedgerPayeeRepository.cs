using Janus.Domain.Models.Core.Aggregate.Payees;
using Janus.Domain.Models.Core.Aggregate.Payees.Entities;

namespace Janus.Domain.Models.Core.Aggregate.Payees.Repository;

public interface ILedgerPayeeRepository
{
    Task AddAsync(LedgerPayee payee, CancellationToken cancellationToken = default);

    Task AddAliasAsync(LedgerPayeeAlias alias, CancellationToken cancellationToken = default);

    Task<LedgerPayee?> GetByIdAsync(Guid ledgerId, Guid payeeId, CancellationToken cancellationToken = default);

    Task<LedgerPayee?> GetByNormalizedKeyAsync(Guid ledgerId, string normalizedKey, CancellationToken cancellationToken = default);

    Task<LedgerPayeeAlias?> GetAliasByNormalizedAsync(Guid ledgerId, string aliasNormalized, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<LedgerPayee>> ListAsync(Guid ledgerId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<LedgerPayeeAlias>> ListAliasesAsync(Guid ledgerId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<(string Memo, int Count)>> ListDistinctMemosAsync(Guid ledgerId, int take, CancellationToken cancellationToken = default);
}