using Common.Application.Authorization.Abstraction;
using Common.Application.Authorization.Contracts;
using Common.Application.Cqrs.Abstractions.Commands.Handler;
using Common.Application.Cqrs.Abstractions.Queries.Handler;
using Common.Domain.Exceptions.Adapters;
using Janus.Application.Budgeting.Ports;
using Janus.Application.Contracts.Budgeting;
using Janus.Application.Contracts.Budgeting.CopyPeriod;
using Janus.Application.Contracts.Budgeting.EmergencyFund;
using Janus.Application.Contracts.Budgeting.GoalAllocation;
using Janus.Application.Contracts.Budgeting.RoundUp;
using Janus.Application.Contracts.Persistence;
using Janus.Application.Ledgers;
using Janus.Domain.Models.Core.Aggregate.BudgetGoals;
using Janus.Domain.Models.Core.Aggregate.BudgetGoals.Enums;
using Janus.Domain.Models.Core.Aggregate.BudgetGoals.Repository;
using Janus.Domain.Models.Core.Aggregate.BudgetLedgerSettings;
using Janus.Domain.Models.Core.Aggregate.BudgetLedgerSettings.Repository;
using Janus.Domain.Models.Core.Aggregate.BudgetPeriods;
using Janus.Domain.Models.Core.Aggregate.BudgetPeriods.Repository;
using Janus.Domain.Models.Core.Aggregate.Ledgers.Enums;
using Janus.Domain.Models.Core.Aggregate.Ledgers.Repository;
using Janus.Domain.Models.Core.Services;

namespace Janus.Application.Budgeting;

internal static class GoalPoolAllocator
{
    public static GoalPoolAllocationResultDto Build(decimal poolAmount, IReadOnlyList<BudgetSavingsGoal> goals)
    {
        var needs = goals.Select(g => new BudgetGoalPriorityAllocator.GoalFundingNeed(
            g.Id, g.Priority, g.SortOrder, g.RemainingToTarget, g.MonthlyContributionCap)).ToArray();

        var allocated = BudgetGoalPriorityAllocator.Allocate(poolAmount, needs);
        var goalById = goals.ToDictionary(g => g.Id);

        var lines = allocated
            .Where(a => a.AssignedAmount > 0m)
            .Select(a => new GoalAllocationLineDto(a.GoalId, goalById[a.GoalId].Name, a.AssignedAmount))
            .ToArray();

        var assignedTotal = allocated.Sum(a => a.AssignedAmount);
        return new GoalPoolAllocationResultDto(poolAmount, poolAmount - assignedTotal, lines);
    }
}

internal sealed class GetBudgetRoundUpRuleAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<GetBudgetRoundUpRuleQuery>
{
    public Task<AuthorizationResult> AuthorizeAsync(GetBudgetRoundUpRuleQuery request, CancellationToken cancellationToken) =>
        LedgerMembership.RequireRoleAsync(currentUser, members, request.LedgerId, cancellationToken,
            LedgerMemberRole.Owner, LedgerMemberRole.Editor, LedgerMemberRole.Viewer);
}

internal sealed class GetBudgetRoundUpRuleQueryHandler(IBudgetRoundUpRuleRepository rules)
    : IQueryHandler<GetBudgetRoundUpRuleQuery, BudgetRoundUpRuleDto>
{
    public async Task<BudgetRoundUpRuleDto> HandleAsync(GetBudgetRoundUpRuleQuery request, CancellationToken cancellationToken)
    {
        var row = await rules.GetByLedgerIdAsync(request.LedgerId, cancellationToken).ConfigureAwait(false)
            ?? BudgetRoundUpRule.Create(request.LedgerId, request.LedgerId);
        return row.ToDto();
    }
}

internal sealed class UpdateBudgetRoundUpRuleAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<UpdateBudgetRoundUpRuleCommand>
{
    public Task<AuthorizationResult> AuthorizeAsync(UpdateBudgetRoundUpRuleCommand request, CancellationToken cancellationToken) =>
        LedgerMembership.RequireRoleAsync(currentUser, members, request.LedgerId, cancellationToken, LedgerMemberRole.Owner, LedgerMemberRole.Editor);
}

internal sealed class UpdateBudgetRoundUpRuleCommandHandler(
    IBudgetRoundUpRuleRepository rules,
    IBudgetSavingsGoalRepository goals,
    IJanusUnitOfWork unitOfWork) : ICommandHandler<UpdateBudgetRoundUpRuleCommand, BudgetRoundUpRuleDto>
{
    public async Task<BudgetRoundUpRuleDto> HandleAsync(UpdateBudgetRoundUpRuleCommand request, CancellationToken cancellationToken)
    {
        if (request.DestinationGoalId is Guid destinationGoalId)
        {
            _ = await goals.GetByIdAsync(request.LedgerId, destinationGoalId, cancellationToken).ConfigureAwait(false)
                ?? throw new NotFoundException("BudgetSavingsGoal", destinationGoalId);
        }

        var row = await rules.GetByLedgerIdForUpdateAsync(request.LedgerId, cancellationToken).ConfigureAwait(false);
        if (row is null)
        {
            row = BudgetRoundUpRule.Create(request.LedgerId, request.LedgerId, request.IsEnabled, request.RoundUpIncrement, request.DestinationGoalId);
            await rules.AddAsync(row, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            var incoming = BudgetRoundUpRule.Create(
                request.LedgerId,
                request.LedgerId,
                request.IsEnabled,
                request.RoundUpIncrement,
                request.DestinationGoalId);
            row.Update(incoming);
        }

        await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return row.ToDto();
    }
}

internal sealed class GetEmergencyFundStatusAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<GetEmergencyFundStatusQuery>
{
    public Task<AuthorizationResult> AuthorizeAsync(GetEmergencyFundStatusQuery request, CancellationToken cancellationToken) =>
        LedgerMembership.RequireRoleAsync(currentUser, members, request.LedgerId, cancellationToken,
            LedgerMemberRole.Owner, LedgerMemberRole.Editor, LedgerMemberRole.Viewer);
}

internal sealed class GetEmergencyFundStatusQueryHandler(
    IBudgetLedgerSettingsRepository settings,
    IBudgetSavingsGoalRepository goals) : IQueryHandler<GetEmergencyFundStatusQuery, EmergencyFundStatusDto>
{
    public async Task<EmergencyFundStatusDto> HandleAsync(GetEmergencyFundStatusQuery request, CancellationToken cancellationToken)
    {
        var row = await settings.GetByLedgerIdAsync(request.LedgerId, cancellationToken).ConfigureAwait(false)
            ?? BudgetLedgerSettings.Create(request.LedgerId, request.LedgerId);

        var computedTarget = BudgetEmergencyFundCalculator.ComputeTargetAmount(row.EmergencyFundMonthlyBaseline, row.EmergencyFundTargetMonths);
        BudgetSavingsGoal? goal = null;
        if (row.EmergencyFundGoalId is Guid goalId)
            goal = await goals.GetByIdAsync(request.LedgerId, goalId, cancellationToken).ConfigureAwait(false);
        else
            goal = await goals.GetEmergencyFundAsync(request.LedgerId, cancellationToken).ConfigureAwait(false);

        return new EmergencyFundStatusDto(
            request.LedgerId,
            row.EmergencyFundMonthlyBaseline,
            row.EmergencyFundTargetMonths,
            computedTarget,
            goal?.Id,
            goal?.SavedAmount,
            goal?.RemainingToTarget);
    }
}

internal sealed class ConfigureEmergencyFundAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<ConfigureEmergencyFundCommand>
{
    public Task<AuthorizationResult> AuthorizeAsync(ConfigureEmergencyFundCommand request, CancellationToken cancellationToken) =>
        LedgerMembership.RequireRoleAsync(currentUser, members, request.LedgerId, cancellationToken, LedgerMemberRole.Owner, LedgerMemberRole.Editor);
}

internal sealed class ConfigureEmergencyFundCommandHandler(
    ILedgerRepository ledgers,
    IBudgetLedgerSettingsRepository settings,
    IBudgetSavingsGoalRepository goals,
    IJanusUnitOfWork unitOfWork) : ICommandHandler<ConfigureEmergencyFundCommand, EmergencyFundStatusDto>
{
    public async Task<EmergencyFundStatusDto> HandleAsync(ConfigureEmergencyFundCommand request, CancellationToken cancellationToken)
    {
        var ledger = await ledgers.GetByIdAsync(request.LedgerId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("Ledger", request.LedgerId);

        var targetAmount = BudgetEmergencyFundCalculator.ComputeTargetAmount(request.MonthlyBaseline, request.TargetMonths);

        var settingsRow = await settings.GetByLedgerIdForUpdateAsync(request.LedgerId, cancellationToken).ConfigureAwait(false);
        if (settingsRow is null)
        {
            settingsRow = BudgetLedgerSettings.Create(request.LedgerId, request.LedgerId);
            await settings.AddAsync(settingsRow, cancellationToken).ConfigureAwait(false);
        }

        var goal = settingsRow.EmergencyFundGoalId is Guid linkedId
            ? await goals.GetByIdForUpdateAsync(request.LedgerId, linkedId, cancellationToken).ConfigureAwait(false)
            : await goals.GetEmergencyFundAsync(request.LedgerId, cancellationToken) is { } existing
                ? await goals.GetByIdForUpdateAsync(request.LedgerId, existing.Id, cancellationToken).ConfigureAwait(false)
                : null;

        if (goal is null && request.CreateGoalIfMissing)
        {
            goal = BudgetSavingsGoal.Create(
                Guid.CreateVersion7(),
                request.LedgerId,
                BudgetSavingsGoalKind.EmergencyFund,
                "Emergency fund",
                targetAmount,
                ledger.BaseCurrencyCode,
                priority: 1,
                sortOrder: 0);
            await goals.AddAsync(goal, cancellationToken).ConfigureAwait(false);
        }
        else if (goal is not null)
        {
            var goalIncoming = BudgetSavingsGoal.Create(
                goal.Id,
                request.LedgerId,
                goal.Kind,
                goal.Name,
                targetAmount,
                goal.CurrencyCode,
                goal.SavedAmount,
                goal.TargetDate,
                goal.Priority,
                goal.SortOrder,
                goal.MonthlyContributionCap,
                goal.GoalTemplateId);
            goal.Update(goalIncoming);
        }

        var settingsIncoming = BudgetLedgerSettings.Create(
            request.LedgerId,
            request.LedgerId,
            settingsRow.CalendarKind,
            request.MonthlyBaseline,
            request.TargetMonths,
            goal?.Id);
        settingsRow.Update(settingsIncoming);
        await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        return new EmergencyFundStatusDto(
            request.LedgerId,
            request.MonthlyBaseline,
            request.TargetMonths,
            targetAmount,
            goal?.Id,
            goal?.SavedAmount,
            goal?.RemainingToTarget);
    }
}

internal sealed class SimulateGoalPoolAllocationAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<SimulateGoalPoolAllocationQuery>
{
    public Task<AuthorizationResult> AuthorizeAsync(SimulateGoalPoolAllocationQuery request, CancellationToken cancellationToken) =>
        LedgerMembership.RequireRoleAsync(currentUser, members, request.LedgerId, cancellationToken,
            LedgerMemberRole.Owner, LedgerMemberRole.Editor, LedgerMemberRole.Viewer);
}

internal sealed class SimulateGoalPoolAllocationQueryHandler(IBudgetSavingsGoalRepository goals)
    : IQueryHandler<SimulateGoalPoolAllocationQuery, GoalPoolAllocationResultDto>
{
    public async Task<GoalPoolAllocationResultDto> HandleAsync(SimulateGoalPoolAllocationQuery request, CancellationToken cancellationToken)
    {
        var active = await goals.ListActiveForLedgerAsync(request.LedgerId, cancellationToken).ConfigureAwait(false);
        return GoalPoolAllocator.Build(request.PoolAmount, active);
    }
}

internal sealed class ApplyGoalPoolAllocationAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<ApplyGoalPoolAllocationCommand>
{
    public Task<AuthorizationResult> AuthorizeAsync(ApplyGoalPoolAllocationCommand request, CancellationToken cancellationToken) =>
        LedgerMembership.RequireRoleAsync(currentUser, members, request.LedgerId, cancellationToken, LedgerMemberRole.Owner, LedgerMemberRole.Editor);
}

internal sealed class ApplyGoalPoolAllocationCommandHandler(
    ILedgerRepository ledgers,
    IBudgetPeriodRepository periods,
    IBudgetSavingsGoalRepository goals,
    IBudgetGoalPeriodContributionRepository contributions,
    IJanusUnitOfWork unitOfWork) : ICommandHandler<ApplyGoalPoolAllocationCommand, GoalPoolAllocationResultDto>
{
    public async Task<GoalPoolAllocationResultDto> HandleAsync(ApplyGoalPoolAllocationCommand request, CancellationToken cancellationToken)
    {
        var ledger = await ledgers.GetByIdAsync(request.LedgerId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("Ledger", request.LedgerId);

        _ = await periods.GetByIdAsync(request.LedgerId, request.PeriodId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("BudgetPeriod", request.PeriodId);

        var active = await goals.ListActiveForLedgerAsync(request.LedgerId, cancellationToken).ConfigureAwait(false);
        var result = GoalPoolAllocator.Build(request.PoolAmount, active);

        foreach (var line in result.Lines)
        {
            var existing = await contributions.GetForPeriodAndGoalForUpdateAsync(
                request.LedgerId, request.PeriodId, line.GoalId, cancellationToken).ConfigureAwait(false);

            if (existing is null)
            {
                var row = BudgetGoalPeriodContribution.Create(
                    Guid.CreateVersion7(),
                    request.LedgerId,
                    request.PeriodId,
                    line.GoalId,
                    line.AssignedAmount,
                    ledger.BaseCurrencyCode);
                await contributions.AddAsync(row, cancellationToken).ConfigureAwait(false);
            }
            else
            {
                var incoming = BudgetGoalPeriodContribution.Create(
                    existing.Id,
                    existing.LedgerId,
                    existing.BudgetPeriodId,
                    existing.BudgetSavingsGoalId,
                    existing.AssignedAmount + line.AssignedAmount,
                    existing.CurrencyCode);
                existing.Update(incoming);
            }
        }

        await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return result;
    }
}

internal sealed class CopyBudgetPeriodWithRolloverAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<CopyBudgetPeriodWithRolloverCommand>
{
    public Task<AuthorizationResult> AuthorizeAsync(CopyBudgetPeriodWithRolloverCommand request, CancellationToken cancellationToken) =>
        LedgerMembership.RequireRoleAsync(currentUser, members, request.LedgerId, cancellationToken, LedgerMemberRole.Owner, LedgerMemberRole.Editor);
}

internal sealed class CopyBudgetPeriodWithRolloverCommandHandler(
    ILedgerRepository ledgers,
    IBudgetPeriodRepository periods,
    IBudgetCategoryAllocationRepository allocations,
    IBudgetActivityReadModel activity,
    IJanusUnitOfWork unitOfWork) : ICommandHandler<CopyBudgetPeriodWithRolloverCommand, BudgetPeriodDto>
{
    public async Task<BudgetPeriodDto> HandleAsync(CopyBudgetPeriodWithRolloverCommand request, CancellationToken cancellationToken)
    {
        _ = await ledgers.GetByIdAsync(request.LedgerId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("Ledger", request.LedgerId);

        var source = await periods.GetByIdAsync(request.LedgerId, request.SourcePeriodId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("BudgetPeriod", request.SourcePeriodId);

        var target = await periods.GetByIdAsync(request.LedgerId, request.TargetPeriodId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("BudgetPeriod", request.TargetPeriodId);

        var sourceAllocations = await allocations.ListForPeriodAsync(request.LedgerId, request.SourcePeriodId, cancellationToken)
            .ConfigureAwait(false);

        var activityByCategory = await activity.GetExpenseTotalsByCategoryAsync(
            request.LedgerId, source.StartOn, source.EndOn, cancellationToken).ConfigureAwait(false);

        var targetRows = new List<BudgetCategoryAllocation>();

        foreach (var src in sourceAllocations)
        {
            activityByCategory.TryGetValue(src.CategoryId, out var spent);
            var carry = BudgetPeriodRolloverCopy.ComputeNextRolloverCarryIn(
                src.PlannedAmount, src.RolloverCarryIn, spent, src.RolloverPolicy);

            var existing = await allocations.GetByPeriodAndCategoryForUpdateAsync(
                request.LedgerId, request.TargetPeriodId, src.CategoryId, cancellationToken).ConfigureAwait(false);

            if (existing is null)
            {
                var row = BudgetCategoryAllocation.Create(
                    Guid.CreateVersion7(),
                    request.LedgerId,
                    request.TargetPeriodId,
                    src.CategoryId,
                    src.PlannedAmount,
                    src.CurrencyCode,
                    src.RolloverPolicy,
                    carry);
                await allocations.AddAsync(row, cancellationToken).ConfigureAwait(false);
                targetRows.Add(row);
            }
            else
            {
                var incoming = BudgetCategoryAllocation.Create(
                    existing.Id,
                    existing.LedgerId,
                    existing.BudgetPeriodId,
                    existing.CategoryId,
                    src.PlannedAmount,
                    existing.CurrencyCode,
                    src.RolloverPolicy,
                    carry);
                existing.Update(incoming);
                targetRows.Add(existing);
            }
        }

        await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return target.ToDetailDto(targetRows);
    }
}