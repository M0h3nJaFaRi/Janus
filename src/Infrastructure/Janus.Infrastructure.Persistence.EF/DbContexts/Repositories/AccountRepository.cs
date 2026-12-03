using Janus.Domain.Models.Core.Aggregate.Accounts;
using Janus.Domain.Models.Core.Aggregate.Accounts.Repository;
using Microsoft.EntityFrameworkCore;

namespace Janus.Infrastructure.Persistence.EF.DbContexts.Repositories;

internal sealed class AccountRepository(JanusDbContext dbContext) : IAccountRepository
{
  public Task<Account?> GetByIdAsync(Guid ledgerId, ulong accountId, CancellationToken cancellationToken = default) =>
    dbContext.Accounts.AsNoTracking()
      .FirstOrDefaultAsync(a => a.LedgerId == ledgerId && a.Id == accountId, cancellationToken);

  public async Task<IReadOnlyList<Account>> ListForLedgerAsync(Guid ledgerId, CancellationToken cancellationToken = default) =>
    await dbContext.Accounts.AsNoTracking()
      .Where(a => a.LedgerId == ledgerId)
      .OrderBy(a => a.Name)
      .ToListAsync(cancellationToken);

  public async Task AddAsync(Account account, CancellationToken cancellationToken = default)
  {
    ArgumentNullException.ThrowIfNull(account);
    await dbContext.Accounts.AddAsync(account, cancellationToken);
  }

  public Task<Account?> GetByIdForUpdateAsync(Guid ledgerId, ulong accountId, CancellationToken cancellationToken = default) =>
    dbContext.Accounts.FirstOrDefaultAsync(a => a.LedgerId == ledgerId && a.Id == accountId, cancellationToken);

  public Task<Account?> GetByCodeAsync(Guid ledgerId, string code, CancellationToken cancellationToken = default) =>
    dbContext.Accounts.AsNoTracking()
      .FirstOrDefaultAsync(a => a.LedgerId == ledgerId && a.Code == code.Trim(), cancellationToken);
}