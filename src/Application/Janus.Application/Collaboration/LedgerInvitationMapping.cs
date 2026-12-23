using Janus.Application.Contracts.Collaboration;
using Janus.Application.Contracts.Ledgers;
using Janus.Domain.Models.Core.Aggregate.Ledgers.Entities;
using Janus.Domain.Models.Core.Aggregate.Ledgers.Enums;

namespace Janus.Application.Collaboration;

internal static class LedgerInvitationMapping
{
    public static LedgerInvitationDto ToDto(this LedgerInvitation row) =>
        new(
            row.Id,
            row.LedgerId,
            row.InviteeEmail,
            (LedgerMemberRoleApi)row.Role,
            row.Status.ToString(),
            row.InvitedByUserId,
            row.ExpiresAtUtc,
            row.AcceptedAtUtc);
}