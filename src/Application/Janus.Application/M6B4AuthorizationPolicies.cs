using Common.Application.Authorization.Abstraction;
using Common.Application.Authorization.Contracts;
using Janus.Application.Collaboration;
using Janus.Application.Contracts.Budgeting;
using Janus.Application.Contracts.Planning;
using Janus.Application.Contracts.Projects;
using Janus.Application.Contracts.Reporting;
using Janus.Application.Ledgers;
using Janus.Domain.Models.Core.Aggregate.Ledgers.Repository;
using Janus.Domain.Models.Core.Collaboration;

namespace Janus.Application;

internal sealed class GetLedgerProjectRollupAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<GetLedgerProjectRollupQuery>
{
    public Task<AuthorizationResult> AuthorizeAsync(GetLedgerProjectRollupQuery request, CancellationToken cancellationToken) =>
        CollaborationAuthorization.RequirePermissionAsync(currentUser, members, request.LedgerId, LedgerPermission.ViewProjects, cancellationToken);
}

internal sealed class GetSafeToSpendAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<GetSafeToSpendQuery>
{
    public Task<AuthorizationResult> AuthorizeAsync(GetSafeToSpendQuery request, CancellationToken cancellationToken) =>
        CollaborationAuthorization.RequirePermissionAsync(currentUser, members, request.LedgerId, LedgerPermission.ExecutePlanningReadModels, cancellationToken);
}

internal sealed class CreatePlanningWishlistItemAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<CreatePlanningWishlistItemCommand>
{
    public Task<AuthorizationResult> AuthorizeAsync(CreatePlanningWishlistItemCommand request, CancellationToken cancellationToken) =>
        CollaborationAuthorization.RequirePermissionAsync(currentUser, members, request.LedgerId, LedgerPermission.ExecutePlanningReadModels, cancellationToken);
}

internal sealed class ListPlanningWishlistItemsAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<ListPlanningWishlistItemsQuery>
{
    public Task<AuthorizationResult> AuthorizeAsync(ListPlanningWishlistItemsQuery request, CancellationToken cancellationToken) =>
        CollaborationAuthorization.RequirePermissionAsync(currentUser, members, request.LedgerId, LedgerPermission.ExecutePlanningReadModels, cancellationToken);
}

internal sealed class GetIrregularIncomeSmoothingAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<GetIrregularIncomeSmoothingQuery>
{
    public Task<AuthorizationResult> AuthorizeAsync(GetIrregularIncomeSmoothingQuery request, CancellationToken cancellationToken) =>
        CollaborationAuthorization.RequirePermissionAsync(currentUser, members, request.LedgerId, LedgerPermission.ExecutePlanningReadModels, cancellationToken);
}

internal sealed class RunWhatIfScenarioAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<RunWhatIfScenarioQuery>
{
    public Task<AuthorizationResult> AuthorizeAsync(RunWhatIfScenarioQuery request, CancellationToken cancellationToken) =>
        CollaborationAuthorization.RequirePermissionAsync(currentUser, members, request.LedgerId, LedgerPermission.ExecutePlanningReadModels, cancellationToken);
}

internal sealed class GetBudgetRebalancingSuggestionsAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<GetBudgetRebalancingSuggestionsQuery>
{
    public Task<AuthorizationResult> AuthorizeAsync(GetBudgetRebalancingSuggestionsQuery request, CancellationToken cancellationToken) =>
        LedgerMembership.RequireMemberAsync(currentUser, members, request.LedgerId, cancellationToken);
}

internal sealed class GetAgeOfMoneyAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<GetAgeOfMoneyQuery>
{
    public Task<AuthorizationResult> AuthorizeAsync(GetAgeOfMoneyQuery request, CancellationToken cancellationToken) =>
        LedgerMembership.RequireMemberAsync(currentUser, members, request.LedgerId, cancellationToken);
}

internal sealed class GetFinancialHealthScoreAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<GetFinancialHealthScoreQuery>
{
    public Task<AuthorizationResult> AuthorizeAsync(GetFinancialHealthScoreQuery request, CancellationToken cancellationToken) =>
        CollaborationAuthorization.RequirePermissionAsync(
            currentUser, members, request.LedgerId, LedgerPermission.ViewHealthScoreAndSummaries, cancellationToken);
}

internal sealed class ListLedgerFinancialSummariesAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<ListLedgerFinancialSummariesQuery>
{
    public Task<AuthorizationResult> AuthorizeAsync(ListLedgerFinancialSummariesQuery request, CancellationToken cancellationToken) =>
        CollaborationAuthorization.RequirePermissionAsync(
            currentUser, members, request.LedgerId, LedgerPermission.ViewHealthScoreAndSummaries, cancellationToken);
}