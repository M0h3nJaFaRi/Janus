using Janus.Domain.Models.Core.Aggregate.Ledgers.Entities;
using Janus.Domain.Models.Core.Aggregate.Ledgers.Repository;
using Janus.Infrastructure.Persistence.EF.DbContexts;
using Microsoft.EntityFrameworkCore;

namespace Janus.Infrastructure.Persistence.EF.DbContexts.Repositories;

internal sealed class LedgerMemberRepository(JanusDbContext dbContext) : ILedgerMemberRepository
{
    public async Task AddAsync(LedgerMember member, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(member);
        await dbContext.LedgerMembers.AddAsync(member, cancellationToken);
    }

    public Task<LedgerMember?> GetByIdAsync(Guid memberId, CancellationToken cancellationToken = default) =>
        dbContext.LedgerMembers.FirstOrDefaultAsync(m => m.Id == memberId, cancellationToken);

    public Task<LedgerMember?> GetByUserAndLedgerAsync(Guid userId, Guid ledgerId, CancellationToken cancellationToken = default) =>
        dbContext.LedgerMembers.AsNoTracking()
            .FirstOrDefaultAsync(m => m.UserId == userId && m.LedgerId == ledgerId, cancellationToken);

    public async Task<IReadOnlyList<LedgerMember>> ListByLedgerAsync(Guid ledgerId, CancellationToken cancellationToken = default) =>
        await dbContext.LedgerMembers.AsNoTracking()
            .Where(m => m.LedgerId == ledgerId)
            .OrderBy(m => m.Role)
            .ThenBy(m => m.UserId)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Guid>> ListLedgerIdsForUserAsync(Guid userId, CancellationToken cancellationToken = default) =>
        await dbContext.LedgerMembers.AsNoTracking()
            .Where(m => m.UserId == userId)
            .Select(m => m.LedgerId)
            .Distinct()
            .ToListAsync(cancellationToken);
}