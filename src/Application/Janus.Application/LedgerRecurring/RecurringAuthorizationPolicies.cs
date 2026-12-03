using Common.Application.Authorization.Abstraction;
using Common.Application.Authorization.Contracts;
using Janus.Application.Contracts.LedgerRecurring;
using Janus.Application.Ledgers;
using Janus.Domain.Models.Core.Aggregate.Ledgers.Enums;
using Janus.Domain.Models.Core.Aggregate.Ledgers.Repository;

namespace Janus.Application.LedgerRecurring;

internal sealed class CreateLedgerRecurringRuleAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<CreateLedgerRecurringRuleCommand>
{
    public Task<AuthorizationResult> AuthorizeAsync(CreateLedgerRecurringRuleCommand request, CancellationToken cancellationToken) =>
        LedgerMembership.RequireRoleAsync(currentUser, members, request.LedgerId, cancellationToken, LedgerMemberRole.Owner, LedgerMemberRole.Editor);
}

internal sealed class UpdateLedgerRecurringRuleAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<UpdateLedgerRecurringRuleCommand>
{
    public Task<AuthorizationResult> AuthorizeAsync(UpdateLedgerRecurringRuleCommand request, CancellationToken cancellationToken) =>
        LedgerMembership.RequireRoleAsync(currentUser, members, request.LedgerId, cancellationToken, LedgerMemberRole.Owner, LedgerMemberRole.Editor);
}

internal sealed class PauseLedgerRecurringRuleAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<PauseLedgerRecurringRuleCommand>
{
    public Task<AuthorizationResult> AuthorizeAsync(PauseLedgerRecurringRuleCommand request, CancellationToken cancellationToken) =>
        LedgerMembership.RequireRoleAsync(currentUser, members, request.LedgerId, cancellationToken, LedgerMemberRole.Owner, LedgerMemberRole.Editor);
}

internal sealed class ResumeLedgerRecurringRuleAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<ResumeLedgerRecurringRuleCommand>
{
    public Task<AuthorizationResult> AuthorizeAsync(ResumeLedgerRecurringRuleCommand request, CancellationToken cancellationToken) =>
        LedgerMembership.RequireRoleAsync(currentUser, members, request.LedgerId, cancellationToken, LedgerMemberRole.Owner, LedgerMemberRole.Editor);
}

internal sealed class EndLedgerRecurringRuleAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<EndLedgerRecurringRuleCommand>
{
    public Task<AuthorizationResult> AuthorizeAsync(EndLedgerRecurringRuleCommand request, CancellationToken cancellationToken) =>
        LedgerMembership.RequireRoleAsync(currentUser, members, request.LedgerId, cancellationToken, LedgerMemberRole.Owner, LedgerMemberRole.Editor);
}

internal sealed class DeleteLedgerRecurringRuleAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<DeleteLedgerRecurringRuleCommand>
{
    public Task<AuthorizationResult> AuthorizeAsync(DeleteLedgerRecurringRuleCommand request, CancellationToken cancellationToken) =>
        LedgerMembership.RequireRoleAsync(currentUser, members, request.LedgerId, cancellationToken, LedgerMemberRole.Owner, LedgerMemberRole.Editor);
}

internal sealed class SkipLedgerRecurringOccurrenceAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<SkipLedgerRecurringOccurrenceCommand>
{
    public Task<AuthorizationResult> AuthorizeAsync(SkipLedgerRecurringOccurrenceCommand request, CancellationToken cancellationToken) =>
        LedgerMembership.RequireRoleAsync(currentUser, members, request.LedgerId, cancellationToken, LedgerMemberRole.Owner, LedgerMemberRole.Editor);
}

internal sealed class EditLedgerRecurringOccurrenceAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<EditLedgerRecurringOccurrenceCommand>
{
    public Task<AuthorizationResult> AuthorizeAsync(EditLedgerRecurringOccurrenceCommand request, CancellationToken cancellationToken) =>
        LedgerMembership.RequireRoleAsync(currentUser, members, request.LedgerId, cancellationToken, LedgerMemberRole.Owner, LedgerMemberRole.Editor);
}

internal sealed class GetLedgerRecurringRuleAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<GetLedgerRecurringRuleQuery>
{
    public Task<AuthorizationResult> AuthorizeAsync(GetLedgerRecurringRuleQuery request, CancellationToken cancellationToken) =>
        LedgerMembership.RequireRoleAsync(currentUser, members, request.LedgerId, cancellationToken,
            LedgerMemberRole.Owner, LedgerMemberRole.Editor, LedgerMemberRole.Viewer);
}

internal sealed class ListLedgerRecurringOccurrencesAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<ListLedgerRecurringOccurrencesQuery>
{
    public Task<AuthorizationResult> AuthorizeAsync(ListLedgerRecurringOccurrencesQuery request, CancellationToken cancellationToken) =>
        LedgerMembership.RequireRoleAsync(currentUser, members, request.LedgerId, cancellationToken,
            LedgerMemberRole.Owner, LedgerMemberRole.Editor, LedgerMemberRole.Viewer);
}