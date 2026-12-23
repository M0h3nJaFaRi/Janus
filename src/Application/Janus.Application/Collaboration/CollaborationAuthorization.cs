using Common.Application.Authorization.Abstraction;
using Common.Application.Authorization.Contracts;
using Janus.Domain.Models.Core.Aggregate.Ledgers.Repository;
using Janus.Domain.Models.Core.Collaboration;

namespace Janus.Application.Collaboration;

internal static class CollaborationAuthorization
{
    public static async Task<AuthorizationResult> RequirePermissionAsync(
        ICurrentUserAccessor currentUser,
        ILedgerMemberRepository members,
        Guid ledgerId,
        LedgerPermission permission,
        CancellationToken cancellationToken)
    {
        if (currentUser.UserId is null)
            return AuthorizationResult.Deny("unauthenticated");

        var row = await members.GetByUserAndLedgerAsync(currentUser.UserId.Value, ledgerId, cancellationToken)
            .ConfigureAwait(false);

        if (row is null)
            return AuthorizationResult.Deny("not_a_member");

        return LedgerPermissionMatrix.IsAllowed(row.Role, permission)
            ? AuthorizationResult.Allow()
            : AuthorizationResult.Deny("insufficient_permission");
    }
}