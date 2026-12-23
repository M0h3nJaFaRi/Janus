using Common.Application.Authorization.Abstraction;
using Common.Application.Authorization.Contracts;
using Janus.Domain.Models.Core.Aggregate.Ledgers.Enums;
using Janus.Domain.Models.Core.Aggregate.Ledgers.Repository;
using Janus.Domain.Models.Core.Collaboration;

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

    public static Task<AuthorizationResult> RequireMemberAsync(
        ICurrentUserAccessor currentUser,
        ILedgerMemberRepository members,
        Guid ledgerId,
        CancellationToken cancellationToken) =>
        RequirePermissionAsync(currentUser, members, ledgerId, LedgerPermission.ReadLedgerData, cancellationToken);

    public static Task<AuthorizationResult> RequireReadAsync(
        ICurrentUserAccessor currentUser,
        ILedgerMemberRepository members,
        Guid ledgerId,
        CancellationToken cancellationToken) =>
        RequirePermissionAsync(currentUser, members, ledgerId, LedgerPermission.ReadLedgerData, cancellationToken);

    public static Task<AuthorizationResult> RequireWriteAsync(
        ICurrentUserAccessor currentUser,
        ILedgerMemberRepository members,
        Guid ledgerId,
        CancellationToken cancellationToken) =>
        RequirePermissionAsync(currentUser, members, ledgerId, LedgerPermission.WriteLedgerData, cancellationToken);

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

    /// <summary>
    /// Legacy role gates; maps common triples to <see cref="LedgerPermissionMatrix"/> (ADR 0017).
    /// </summary>
    public static async Task<AuthorizationResult> RequireRoleAsync(
        ICurrentUserAccessor currentUser,
        ILedgerMemberRepository members,
        Guid ledgerId,
        CancellationToken cancellationToken,
        params LedgerMemberRole[] allowed)
    {
        if (allowed.Length == 3
            && allowed.Contains(LedgerMemberRole.Owner)
            && allowed.Contains(LedgerMemberRole.Editor)
            && allowed.Contains(LedgerMemberRole.Viewer))
        {
            return await RequireReadAsync(currentUser, members, ledgerId, cancellationToken).ConfigureAwait(false);
        }

        if (allowed.Length == 2
            && allowed.Contains(LedgerMemberRole.Owner)
            && allowed.Contains(LedgerMemberRole.Editor))
        {
            return await RequireWriteAsync(currentUser, members, ledgerId, cancellationToken).ConfigureAwait(false);
        }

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