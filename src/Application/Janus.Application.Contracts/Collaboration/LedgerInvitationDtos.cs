using Janus.Application.Contracts.Ledgers;

namespace Janus.Application.Contracts.Collaboration;

public sealed record LedgerInvitationDto(
    Guid Id,
    Guid LedgerId,
    string InviteeEmail,
    LedgerMemberRoleApi Role,
    string Status,
    Guid InvitedByUserId,
    DateTimeOffset ExpiresAtUtc,
    DateTimeOffset? AcceptedAtUtc);

public sealed record MyLedgerPermissionsDto(
    Guid LedgerId,
    LedgerMemberRoleApi Role,
    IReadOnlyList<string> Permissions);