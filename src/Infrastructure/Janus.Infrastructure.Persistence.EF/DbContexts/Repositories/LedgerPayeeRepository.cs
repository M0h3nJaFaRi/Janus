using Janus.Domain.Models.Core.Aggregate.Payees;
using Janus.Domain.Models.Core.Aggregate.Payees.Entities;
using Janus.Domain.Models.Core.Aggregate.Payees.Repository;
using Microsoft.EntityFrameworkCore;

namespace Janus.Infrastructure.Persistence.EF.DbContexts.Repositories;

internal sealed class LedgerPayeeRepository(JanusDbContext dbContext) : ILedgerPayeeRepository
{
    public async Task AddAsync(LedgerPayee payee, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(payee);
        await dbContext.LedgerPayees.AddAsync(payee, cancellationToken).ConfigureAwait(false);
    }

    public async Task AddAliasAsync(LedgerPayeeAlias alias, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(alias);
        await dbContext.LedgerPayeeAliases.AddAsync(alias, cancellationToken).ConfigureAwait(false);
    }

    public Task<LedgerPayee?> GetByIdAsync(Guid ledgerId, Guid payeeId, CancellationToken cancellationToken = default) =>
        dbContext.LedgerPayees.AsNoTracking()
            .FirstOrDefaultAsync(p => p.LedgerId == ledgerId && p.Id == payeeId, cancellationToken);

    public Task<LedgerPayee?> GetByNormalizedKeyAsync(Guid ledgerId, string normalizedKey, CancellationToken cancellationToken = default) =>
        dbContext.LedgerPayees.AsNoTracking()
            .FirstOrDefaultAsync(p => p.LedgerId == ledgerId && p.NormalizedKey == normalizedKey, cancellationToken);

    public Task<LedgerPayeeAlias?> GetAliasByNormalizedAsync(Guid ledgerId, string aliasNormalized, CancellationToken cancellationToken = default) =>
        dbContext.LedgerPayeeAliases.AsNoTracking()
            .FirstOrDefaultAsync(a => a.LedgerId == ledgerId && a.AliasNormalized == aliasNormalized, cancellationToken);

    public async Task<IReadOnlyList<LedgerPayee>> ListAsync(Guid ledgerId, CancellationToken cancellationToken = default) =>
        await dbContext.LedgerPayees.AsNoTracking()
            .Where(p => p.LedgerId == ledgerId)
            .OrderBy(p => p.DisplayName)
            .ThenBy(p => p.Id)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<LedgerPayeeAlias>> ListAliasesAsync(Guid ledgerId, CancellationToken cancellationToken = default) =>
        await dbContext.LedgerPayeeAliases.AsNoTracking()
            .Where(a => a.LedgerId == ledgerId)
            .OrderBy(a => a.AliasText)
            .ThenBy(a => a.Id)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<(string Memo, int Count)>> ListDistinctMemosAsync(
        Guid ledgerId,
        int take,
        CancellationToken cancellationToken = default)
    {
        var rows = await dbContext.LedgerTransactions.AsNoTracking()
            .Where(t => t.LedgerId == ledgerId && t.Memo != null)
            .GroupBy(t => t.Memo!)
            .Select(g => new { Memo = g.Key, Count = g.Count() })
            .OrderByDescending(x => x.Count)
            .ThenBy(x => x.Memo)
            .Take(take)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);

        return rows.Select(x => (x.Memo, x.Count)).ToList();
    }
}