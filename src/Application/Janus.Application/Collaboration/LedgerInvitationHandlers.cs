using Common.Application.Authorization.Abstraction;
using Common.Application.Authorization.Contracts;
using Common.Application.Cqrs.Abstractions.Commands.Handler;
using Common.Application.Cqrs.Abstractions.Queries.Handler;
using Common.Domain.Exceptions.Adapters;
using Framework.Time;
using Janus.Application.Contracts.Collaboration;
using Janus.Application.Contracts.Ledgers;
using Janus.Application.Contracts.Persistence;
using Janus.Application.Ledgers;
using Janus.Domain.Models.Core.Aggregate.Ledgers.Entities;
using Janus.Domain.Models.Core.Aggregate.Ledgers.Enums;
using Janus.Domain.Models.Core.Aggregate.Ledgers.Repository;
using Janus.Domain.Models.Core.Aggregate.Users.Repository;
using Janus.Domain.Models.Core.Collaboration;

namespace Janus.Application.Collaboration;

internal static class LedgerInvitationDefaults
{
    public static readonly TimeSpan DefaultTtl = TimeSpan.FromDays(7);
}

internal sealed class CreateLedgerInvitationAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<CreateLedgerInvitationCommand>
{
    public Task<AuthorizationResult> AuthorizeAsync(CreateLedgerInvitationCommand request, CancellationToken cancellationToken) =>
        LedgerMembership.RequirePermissionAsync(
            currentUser, members, request.LedgerId, LedgerPermission.ManageMembers, cancellationToken);
}

internal sealed class CreateLedgerInvitationCommandHandler(
    ICurrentUserAccessor currentUser,
    ILedgerRepository ledgers,
    ILedgerMemberRepository members,
    ILedgerInvitationRepository invitations,
    IUserRepository users,
    ISystemClock clock,
    IJanusUnitOfWork unitOfWork) : ICommandHandler<CreateLedgerInvitationCommand, LedgerInvitationDto>
{
    public async Task<LedgerInvitationDto> HandleAsync(CreateLedgerInvitationCommand request, CancellationToken cancellationToken)
    {
        var inviterId = currentUser.UserId!.Value;

        if (!await ledgers.ExistsAsync(request.LedgerId, cancellationToken).ConfigureAwait(false))
            throw new NotFoundException("Ledger", request.LedgerId);

        var normalized = LedgerInvitation.NormalizeEmail(request.InviteeEmail);
        var existingMember = await users.GetByEmailAsync(normalized, cancellationToken).ConfigureAwait(false);
        if (existingMember is not null)
        {
            var membership = await members.GetByUserAndLedgerAsync(existingMember.Id, request.LedgerId, cancellationToken)
                .ConfigureAwait(false);
            if (membership is not null)
                throw new AlreadyExistsException("LedgerMember", existingMember.Id);
        }

        var pending = await invitations.GetPendingByLedgerAndEmailAsync(request.LedgerId, normalized, cancellationToken)
            .ConfigureAwait(false);
        if (pending is not null)
            throw new AlreadyExistsException("LedgerInvitation", normalized);

        var now = clock.UtcNow;
        var row = LedgerInvitation.Create(
            Guid.CreateVersion7(),
            request.LedgerId,
            normalized,
            request.Role.ToDomain(),
            inviterId,
            now.Add(LedgerInvitationDefaults.DefaultTtl));

        await invitations.AddAsync(row, cancellationToken).ConfigureAwait(false);
        await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return row.ToDto();
    }
}

internal sealed class RevokeLedgerInvitationAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<RevokeLedgerInvitationCommand>
{
    public Task<AuthorizationResult> AuthorizeAsync(RevokeLedgerInvitationCommand request, CancellationToken cancellationToken) =>
        LedgerMembership.RequirePermissionAsync(
            currentUser, members, request.LedgerId, LedgerPermission.ManageMembers, cancellationToken);
}

internal sealed class RevokeLedgerInvitationCommandHandler(
    ILedgerInvitationRepository invitations,
    IJanusUnitOfWork unitOfWork) : ICommandHandler<RevokeLedgerInvitationCommand, bool>
{
    public async Task<bool> HandleAsync(RevokeLedgerInvitationCommand request, CancellationToken cancellationToken)
    {
        var row = await invitations.GetByIdForUpdateAsync(request.InvitationId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("LedgerInvitation", request.InvitationId);

        if (row.LedgerId != request.LedgerId)
            throw new NotFoundException("LedgerInvitation", request.InvitationId);

        row.Revoke();
        await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}

internal sealed class AcceptLedgerInvitationAuthorizationPolicy(ICurrentUserAccessor currentUser)
    : IAuthorizationPolicy<AcceptLedgerInvitationCommand>
{
    public Task<AuthorizationResult> AuthorizeAsync(AcceptLedgerInvitationCommand request, CancellationToken cancellationToken) =>
        LedgerMembership.RequireAuthenticatedAsync(currentUser, cancellationToken);
}

internal sealed class AcceptLedgerInvitationCommandHandler(
    ICurrentUserAccessor currentUser,
    ILedgerInvitationRepository invitations,
    ILedgerMemberRepository members,
    IUserRepository users,
    ISystemClock clock,
    IJanusUnitOfWork unitOfWork) : ICommandHandler<AcceptLedgerInvitationCommand, LedgerMemberDto>
{
    public async Task<LedgerMemberDto> HandleAsync(AcceptLedgerInvitationCommand request, CancellationToken cancellationToken)
    {
        var userId = currentUser.UserId!.Value;
        var user = await users.GetByIdAsync(userId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("User", userId);

        if (string.IsNullOrWhiteSpace(user.Email))
            throw new InvalidOperationException("User profile must include an email to accept ledger invitations.");

        var row = await invitations.GetByIdForUpdateAsync(request.InvitationId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("LedgerInvitation", request.InvitationId);

        var now = clock.UtcNow;
        row.MarkExpired(now);
        row.Accept(userId, user.Email, now);

        var existing = await members.GetByUserAndLedgerAsync(userId, row.LedgerId, cancellationToken).ConfigureAwait(false);
        if (existing is not null)
            throw new AlreadyExistsException("LedgerMember", userId);

        var member = LedgerMember.Create(Guid.CreateVersion7(), row.LedgerId, userId, row.Role);
        await members.AddAsync(member, cancellationToken).ConfigureAwait(false);
        await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return member.ToDto();
    }
}

internal sealed class ListLedgerInvitationsAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<ListLedgerInvitationsQuery>
{
    public Task<AuthorizationResult> AuthorizeAsync(ListLedgerInvitationsQuery request, CancellationToken cancellationToken) =>
        LedgerMembership.RequirePermissionAsync(
            currentUser, members, request.LedgerId, LedgerPermission.ManageMembers, cancellationToken);
}

internal sealed class ListLedgerInvitationsQueryHandler(ILedgerInvitationRepository invitations)
    : IQueryHandler<ListLedgerInvitationsQuery, IReadOnlyList<LedgerInvitationDto>>
{
    public async Task<IReadOnlyList<LedgerInvitationDto>> HandleAsync(
        ListLedgerInvitationsQuery request,
        CancellationToken cancellationToken)
    {
        LedgerInvitationStatus? status = null;
        if (!string.IsNullOrWhiteSpace(request.StatusFilter)
            && Enum.TryParse<LedgerInvitationStatus>(request.StatusFilter, ignoreCase: true, out var parsed))
        {
            status = parsed;
        }

        var rows = await invitations.ListByLedgerAsync(request.LedgerId, status, cancellationToken).ConfigureAwait(false);
        return rows.Select(r => r.ToDto()).ToList();
    }
}

internal sealed class ListMyPendingInvitationsAuthorizationPolicy(ICurrentUserAccessor currentUser)
    : IAuthorizationPolicy<ListMyPendingInvitationsQuery>
{
    public Task<AuthorizationResult> AuthorizeAsync(ListMyPendingInvitationsQuery request, CancellationToken cancellationToken) =>
        LedgerMembership.RequireAuthenticatedAsync(currentUser, cancellationToken);
}

internal sealed class ListMyPendingInvitationsQueryHandler(
    ICurrentUserAccessor currentUser,
    IUserRepository users,
    ILedgerInvitationRepository invitations,
    ISystemClock clock) : IQueryHandler<ListMyPendingInvitationsQuery, IReadOnlyList<LedgerInvitationDto>>
{
    public async Task<IReadOnlyList<LedgerInvitationDto>> HandleAsync(
        ListMyPendingInvitationsQuery request,
        CancellationToken cancellationToken)
    {
        var user = await users.GetByIdAsync(currentUser.UserId!.Value, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("User", currentUser.UserId.Value);

        if (string.IsNullOrWhiteSpace(user.Email))
            return Array.Empty<LedgerInvitationDto>();

        var normalized = LedgerInvitation.NormalizeEmail(user.Email);
        var rows = await invitations.ListPendingForEmailAsync(normalized, cancellationToken).ConfigureAwait(false);
        var now = clock.UtcNow;
        return rows.Where(r => r.ExpiresAtUtc > now).Select(r => r.ToDto()).ToList();
    }
}

internal sealed class GetMyLedgerPermissionsAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<GetMyLedgerPermissionsQuery>
{
    public Task<AuthorizationResult> AuthorizeAsync(GetMyLedgerPermissionsQuery request, CancellationToken cancellationToken) =>
        LedgerMembership.RequireReadAsync(currentUser, members, request.LedgerId, cancellationToken);
}

internal sealed class GetMyLedgerPermissionsQueryHandler(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IQueryHandler<GetMyLedgerPermissionsQuery, MyLedgerPermissionsDto>
{
    public async Task<MyLedgerPermissionsDto> HandleAsync(GetMyLedgerPermissionsQuery request, CancellationToken cancellationToken)
    {
        var row = await members.GetByUserAndLedgerAsync(currentUser.UserId!.Value, request.LedgerId, cancellationToken)
            .ConfigureAwait(false)
            ?? throw new NotFoundException("LedgerMember", request.LedgerId);

        var perms = LedgerPermissionCatalog.ForRole(row.Role).Select(p => p.ToString()).ToList();
        return new MyLedgerPermissionsDto(request.LedgerId, (LedgerMemberRoleApi)row.Role, perms);
    }
}