using Common.Application.Authorization.Abstraction;
using Common.Application.Authorization.Contracts;
using Janus.Application.Ledgers;
using Janus.Domain.Models.Core.Aggregate.Ledgers.Repository;
using Janus.Domain.Models.Core.Collaboration;

namespace Janus.Application.Collaboration;

internal static class CollaborationAuthorization
{
    public static Task<AuthorizationResult> RequirePermissionAsync(
        ICurrentUserAccessor currentUser,
        ILedgerMemberRepository members,
        Guid ledgerId,
        LedgerPermission permission,
        CancellationToken cancellationToken) =>
        LedgerMembership.RequirePermissionAsync(currentUser, members, ledgerId, permission, cancellationToken);
}