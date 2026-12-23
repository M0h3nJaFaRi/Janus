using Janus.Domain.Models.Core.Aggregate.Ledgers.Entities;
using Janus.Domain.Models.Core.Aggregate.Ledgers.Enums;

namespace Janus.Domain.Models.Core.Aggregate.Ledgers.Repository;

public interface ILedgerInvitationRepository
{
    Task<LedgerInvitation?> GetByIdAsync(Guid invitationId, CancellationToken cancellationToken = default);

    Task<LedgerInvitation?> GetByIdForUpdateAsync(Guid invitationId, CancellationToken cancellationToken = default);

    Task<LedgerInvitation?> GetPendingByLedgerAndEmailAsync(
        Guid ledgerId,
        string normalizedEmail,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<LedgerInvitation>> ListByLedgerAsync(
        Guid ledgerId,
        LedgerInvitationStatus? status,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<LedgerInvitation>> ListPendingForEmailAsync(
        string normalizedEmail,
        CancellationToken cancellationToken = default);

    Task AddAsync(LedgerInvitation invitation, CancellationToken cancellationToken = default);
}