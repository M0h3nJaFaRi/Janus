using Common.Application.Authorization.Abstraction;
using Common.Application.Authorization.Contracts;
using Janus.Domain.Models.Core.Aggregate.Ledgers.Enums;
using Janus.Domain.Models.Core.Aggregate.Ledgers.Repository;

namespace Janus.Application.Ledgers;

internal static class LedgerMembership
{
    public static async Task<AuthorizationResult> RequireAuthenticatedAsync(
        ICurrentUserAccessor currentUser,
        CancellationToken cancellationToken)
    {
        _ = cancellationToken;
        return currentUser.UserId is null
            ? AuthorizationResult.Deny("unauthenticated")
            : AuthorizationResult.Allow();
    }

    public static async Task<AuthorizationResult> RequireMemberAsync(
        ICurrentUserAccessor currentUser,
        ILedgerMemberRepository members,
        Guid ledgerId,
        CancellationToken cancellationToken)
    {
        var auth = await RequireAuthenticatedAsync(currentUser, cancellationToken).ConfigureAwait(false);
        if (!auth.Allowed)
            return auth;

        var row = await members.GetByUserAndLedgerAsync(currentUser.UserId!.Value, ledgerId, cancellationToken)
            .ConfigureAwait(false);

        return row is null
            ? AuthorizationResult.Deny("not_a_member")
            : AuthorizationResult.Allow();
    }

    public static async Task<AuthorizationResult> RequireRoleAsync(
        ICurrentUserAccessor currentUser,
        ILedgerMemberRepository members,
        Guid ledgerId,
        CancellationToken cancellationToken,
        params LedgerMemberRole[] allowed)
    {
        var auth = await RequireAuthenticatedAsync(currentUser, cancellationToken).ConfigureAwait(false);
        if (!auth.Allowed)
            return auth;

        var row = await members.GetByUserAndLedgerAsync(currentUser.UserId!.Value, ledgerId, cancellationToken)
            .ConfigureAwait(false);

        if (row is null)
            return AuthorizationResult.Deny("not_a_member");

        return allowed.Contains(row.Role)
            ? AuthorizationResult.Allow()
            : AuthorizationResult.Deny("insufficient_role");
    }
}