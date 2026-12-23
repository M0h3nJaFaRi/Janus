using Common.Application.Authorization.Abstraction;
using Common.Application.Authorization.Contracts;
using Common.Application.Cqrs.Abstractions.Commands.Handler;
using Common.Domain.Exceptions.Adapters;
using Janus.Application.Contracts.Ledgers;
using Janus.Application.Contracts.Ledgers.AddLedgerMember;
using Janus.Application.Contracts.Ledgers.ChangeLedgerMemberRole;
using Janus.Application.Contracts.Ledgers.RemoveLedgerMember;
using Janus.Application.Contracts.Persistence;
using Janus.Domain.Models.Core.Aggregate.Ledgers.Entities;
using Janus.Domain.Models.Core.Aggregate.Ledgers.Enums;
using Janus.Domain.Models.Core.Aggregate.Ledgers.Repository;
using Janus.Domain.Models.Core.Collaboration;

namespace Janus.Application.Ledgers.Commands;

internal sealed class AddLedgerMemberAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<AddLedgerMemberCommand>
{
    public Task<AuthorizationResult> AuthorizeAsync(AddLedgerMemberCommand request, CancellationToken cancellationToken) =>
        LedgerMembership.RequirePermissionAsync(
            currentUser, members, request.LedgerId, LedgerPermission.ManageMembers, cancellationToken);
}

internal sealed class AddLedgerMemberCommandHandler(
    ILedgerRepository ledgers,
    ILedgerMemberRepository members,
    IJanusUnitOfWork unitOfWork) : ICommandHandler<AddLedgerMemberCommand, LedgerMemberDto>
{
    public async Task<LedgerMemberDto> HandleAsync(AddLedgerMemberCommand request, CancellationToken cancellationToken)
    {
        if (!await ledgers.ExistsAsync(request.LedgerId, cancellationToken).ConfigureAwait(false))
            throw new NotFoundException("Ledger", request.LedgerId);

        var existing = await members.GetByUserAndLedgerAsync(request.UserId, request.LedgerId, cancellationToken)
            .ConfigureAwait(false);
        if (existing is not null)
            throw new AlreadyExistsException("LedgerMember", request.UserId);

        var member = LedgerMember.Create(
            Guid.CreateVersion7(),
            request.LedgerId,
            request.UserId,
            request.Role.ToDomain());

        await members.AddAsync(member, cancellationToken).ConfigureAwait(false);
        await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return member.ToDto();
    }
}

internal sealed class ChangeLedgerMemberRoleAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<ChangeLedgerMemberRoleCommand>
{
    public Task<AuthorizationResult> AuthorizeAsync(ChangeLedgerMemberRoleCommand request, CancellationToken cancellationToken) =>
        LedgerMembership.RequirePermissionAsync(
            currentUser, members, request.LedgerId, LedgerPermission.ManageMembers, cancellationToken);
}

internal sealed class ChangeLedgerMemberRoleCommandHandler(
    ILedgerMemberRepository members,
    IJanusUnitOfWork unitOfWork) : ICommandHandler<ChangeLedgerMemberRoleCommand, LedgerMemberDto>
{
    public async Task<LedgerMemberDto> HandleAsync(ChangeLedgerMemberRoleCommand request, CancellationToken cancellationToken)
    {
        var member = await members.GetByIdAsync(request.MemberId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("LedgerMember", request.MemberId);

        if (member.LedgerId != request.LedgerId)
            throw new NotFoundException("LedgerMember", request.MemberId);

        member.ChangeRole(request.Role.ToDomain());
        await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return member.ToDto();
    }
}

internal sealed class RemoveLedgerMemberAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<RemoveLedgerMemberCommand>
{
    public Task<AuthorizationResult> AuthorizeAsync(RemoveLedgerMemberCommand request, CancellationToken cancellationToken) =>
        LedgerMembership.RequirePermissionAsync(
            currentUser, members, request.LedgerId, LedgerPermission.ManageMembers, cancellationToken);
}

internal sealed class RemoveLedgerMemberCommandHandler(
    ILedgerMemberRepository members,
    IJanusUnitOfWork unitOfWork) : ICommandHandler<RemoveLedgerMemberCommand, bool>
{
    public async Task<bool> HandleAsync(RemoveLedgerMemberCommand request, CancellationToken cancellationToken)
    {
        var member = await members.GetByIdAsync(request.MemberId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("LedgerMember", request.MemberId);

        if (member.LedgerId != request.LedgerId)
            throw new NotFoundException("LedgerMember", request.MemberId);

        member.Remove();
        await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}