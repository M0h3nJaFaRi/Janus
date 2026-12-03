using Janus.Domain.Models.Core.Aggregate.Accounts;

namespace Janus.Domain.Models.Core.Aggregate.Accounts.Repository;

/// <summary>
/// Chart-of-accounts persistence port.
/// </summary>
public interface IAccountRepository
{
  Task<Account?> GetByIdAsync(Guid ledgerId, ulong accountId, CancellationToken cancellationToken = default);

  Task<IReadOnlyList<Account>> ListForLedgerAsync(Guid ledgerId, CancellationToken cancellationToken = default);

  Task AddAsync(Account account, CancellationToken cancellationToken = default);

  Task<Account?> GetByIdForUpdateAsync(Guid ledgerId, ulong accountId, CancellationToken cancellationToken = default);

  Task<Account?> GetByCodeAsync(Guid ledgerId, string code, CancellationToken cancellationToken = default);
}