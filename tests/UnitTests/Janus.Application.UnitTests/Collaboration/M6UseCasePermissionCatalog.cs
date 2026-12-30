using Janus.Application.Contracts.Budgeting;
using Janus.Application.Contracts.Collaboration;
using Janus.Application.Contracts.Ledgers.AddLedgerMember;
using Janus.Application.Contracts.Ledgers.ChangeLedgerMemberRole;
using Janus.Application.Contracts.Ledgers.ListLedgerMembers;
using Janus.Application.Contracts.Ledgers.RemoveLedgerMember;
using Janus.Application.Contracts.Planning;
using Janus.Application.Contracts.Projects;
using Janus.Application.Contracts.Reporting;
using Janus.Domain.Models.Core.Collaboration;

namespace Janus.Application.UnitTests.Collaboration;

/// <summary>M6-T9: maps collaboration / planning / reporting CQRS requests to ADR 0017 permissions.</summary>
internal static class M6UseCasePermissionCatalog
{
    internal enum AuthMode
    {
        LedgerPermission,
        ReadLedgerMember,
        AuthenticatedOnly,
        AllowAnonymous,
    }

    internal sealed record Entry(Type RequestType, AuthMode Mode, LedgerPermission? Permission = null);

    internal static IReadOnlyList<Entry> All { get; } =
    [
        new(typeof(CreateLedgerCounterpartyCommand), AuthMode.LedgerPermission, LedgerPermission.ManageCounterparties),
        new(typeof(ListLedgerCounterpartiesQuery), AuthMode.LedgerPermission, LedgerPermission.ViewCounterparties),
        new(typeof(PostCounterpartyLoanEntryCommand), AuthMode.LedgerPermission, LedgerPermission.ManageCounterparties),
        new(typeof(ListCounterpartyLoanEntriesQuery), AuthMode.LedgerPermission, LedgerPermission.ViewCounterparties),
        new(typeof(GetCounterpartyBalanceQuery), AuthMode.LedgerPermission, LedgerPermission.ViewCounterparties),
        new(typeof(CreateLedgerExpenseShareCommand), AuthMode.LedgerPermission, LedgerPermission.ManageExpenseShares),
        new(typeof(MarkLedgerExpenseShareSettledCommand), AuthMode.LedgerPermission, LedgerPermission.ManageExpenseShares),
        new(typeof(RecordLedgerExpenseSettlementCommand), AuthMode.LedgerPermission, LedgerPermission.ManageExpenseShares),
        new(typeof(ListLedgerExpenseSharesQuery), AuthMode.LedgerPermission, LedgerPermission.ViewExpenseShares),
        new(typeof(GetLedgerExpenseShareQuery), AuthMode.LedgerPermission, LedgerPermission.ViewExpenseShares),
        new(typeof(GetExpenseShareSettleUpPlanQuery), AuthMode.LedgerPermission, LedgerPermission.ViewExpenseShares),
        new(typeof(ListLedgerExpenseSettlementsQuery), AuthMode.LedgerPermission, LedgerPermission.ViewExpenseShares),
        new(typeof(CreateLedgerInvitationCommand), AuthMode.LedgerPermission, LedgerPermission.ManageMembers),
        new(typeof(RevokeLedgerInvitationCommand), AuthMode.LedgerPermission, LedgerPermission.ManageMembers),
        new(typeof(AcceptLedgerInvitationCommand), AuthMode.AuthenticatedOnly),
        new(typeof(ListLedgerInvitationsQuery), AuthMode.LedgerPermission, LedgerPermission.ManageMembers),
        new(typeof(ListMyPendingInvitationsQuery), AuthMode.AuthenticatedOnly),
        new(typeof(GetMyLedgerPermissionsQuery), AuthMode.ReadLedgerMember),
        new(typeof(AddLedgerMemberCommand), AuthMode.LedgerPermission, LedgerPermission.ManageMembers),
        new(typeof(ChangeLedgerMemberRoleCommand), AuthMode.LedgerPermission, LedgerPermission.ManageMembers),
        new(typeof(RemoveLedgerMemberCommand), AuthMode.LedgerPermission, LedgerPermission.ManageMembers),
        new(typeof(ListLedgerMembersQuery), AuthMode.ReadLedgerMember),
        new(typeof(CreateLedgerProjectCommand), AuthMode.LedgerPermission, LedgerPermission.ManageProjects),
        new(typeof(UpdateLedgerProjectCommand), AuthMode.LedgerPermission, LedgerPermission.ManageProjects),
        new(typeof(ArchiveLedgerProjectCommand), AuthMode.LedgerPermission, LedgerPermission.ManageProjects),
        new(typeof(ListLedgerProjectsQuery), AuthMode.LedgerPermission, LedgerPermission.ViewProjects),
        new(typeof(GetLedgerProjectRollupQuery), AuthMode.LedgerPermission, LedgerPermission.ViewProjects),
        new(typeof(AssignLedgerTransactionProjectCommand), AuthMode.LedgerPermission, LedgerPermission.ManageProjects),
        new(typeof(GetSafeToSpendQuery), AuthMode.LedgerPermission, LedgerPermission.ExecutePlanningReadModels),
        new(typeof(SimulateLoanQuery), AuthMode.AllowAnonymous),
        new(typeof(PlanDebtPayoffQuery), AuthMode.AllowAnonymous),
        new(typeof(CreatePlanningWishlistItemCommand), AuthMode.LedgerPermission, LedgerPermission.ExecutePlanningReadModels),
        new(typeof(ListPlanningWishlistItemsQuery), AuthMode.LedgerPermission, LedgerPermission.ExecutePlanningReadModels),
        new(typeof(GetIrregularIncomeSmoothingQuery), AuthMode.LedgerPermission, LedgerPermission.ExecutePlanningReadModels),
        new(typeof(RunWhatIfScenarioQuery), AuthMode.LedgerPermission, LedgerPermission.ExecutePlanningReadModels),
        new(typeof(GetBudgetRebalancingSuggestionsQuery), AuthMode.ReadLedgerMember),
        new(typeof(GetAgeOfMoneyQuery), AuthMode.ReadLedgerMember),
        new(typeof(GetFinancialHealthScoreQuery), AuthMode.LedgerPermission, LedgerPermission.ViewHealthScoreAndSummaries),
        new(typeof(ListLedgerFinancialSummariesQuery), AuthMode.LedgerPermission, LedgerPermission.ViewHealthScoreAndSummaries),
        new(typeof(GenerateDueFinancialSummariesCommand), AuthMode.AllowAnonymous),
    ];

    internal static LedgerPermission EffectivePermission(Entry entry) =>
        entry.Mode switch
        {
            AuthMode.ReadLedgerMember => LedgerPermission.ReadLedgerData,
            AuthMode.LedgerPermission => entry.Permission
                ?? throw new InvalidOperationException($"Missing permission for {entry.RequestType.Name}."),
            _ => throw new InvalidOperationException($"No ledger permission for {entry.RequestType.Name} ({entry.Mode})."),
        };
}