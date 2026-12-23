using Janus.Domain.Models.Core.Aggregate.Ledgers.Entities;
using Janus.Domain.Models.Core.Aggregate.Ledgers.Enums;
using Janus.Domain.Models.Core.Aggregate.Ledgers.Repository;
using Microsoft.EntityFrameworkCore;

namespace Janus.Infrastructure.Persistence.EF.DbContexts.Repositories;

internal sealed class LedgerInvitationRepository(JanusDbContext dbContext) : ILedgerInvitationRepository
{
    public Task<LedgerInvitation?> GetByIdAsync(Guid invitationId, CancellationToken cancellationToken = default) =>
        dbContext.LedgerInvitations.AsNoTracking().FirstOrDefaultAsync(i => i.Id == invitationId, cancellationToken);

    public Task<LedgerInvitation?> GetByIdForUpdateAsync(Guid invitationId, CancellationToken cancellationToken = default) =>
        dbContext.LedgerInvitations.FirstOrDefaultAsync(i => i.Id == invitationId, cancellationToken);

    public Task<LedgerInvitation?> GetPendingByLedgerAndEmailAsync(
        Guid ledgerId,
        string normalizedEmail,
        CancellationToken cancellationToken = default) =>
        dbContext.LedgerInvitations.FirstOrDefaultAsync(
            i => i.LedgerId == ledgerId
                 && i.InviteeEmail == normalizedEmail
                 && i.Status == LedgerInvitationStatus.Pending,
            cancellationToken);

    public async Task<IReadOnlyList<LedgerInvitation>> ListByLedgerAsync(
        Guid ledgerId,
        LedgerInvitationStatus? status,
        CancellationToken cancellationToken = default)
    {
        var query = dbContext.LedgerInvitations.AsNoTracking().Where(i => i.LedgerId == ledgerId);
        if (status is not null)
            query = query.Where(i => i.Status == status);

        return await query.OrderByDescending(i => i.CreatedAt).ToListAsync(cancellationToken).ConfigureAwait(false);
    }

    public async Task<IReadOnlyList<LedgerInvitation>> ListPendingForEmailAsync(
        string normalizedEmail,
        CancellationToken cancellationToken = default) =>
        await dbContext.LedgerInvitations.AsNoTracking()
            .Where(i => i.InviteeEmail == normalizedEmail && i.Status == LedgerInvitationStatus.Pending)
            .OrderByDescending(i => i.CreatedAt)
            .ToListAsync(cancellationToken).ConfigureAwait(false);

    public async Task AddAsync(LedgerInvitation invitation, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(invitation);
        await dbContext.LedgerInvitations.AddAsync(invitation, cancellationToken).ConfigureAwait(false);
    }
}