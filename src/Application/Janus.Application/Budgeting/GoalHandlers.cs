using Common.Application.Authorization.Abstraction;
using Common.Application.Authorization.Contracts;
using Common.Application.Cqrs.Abstractions.Commands.Handler;
using Common.Application.Cqrs.Abstractions.Queries.Handler;
using Common.Domain.Exceptions.Adapters;
using Janus.Application.Contracts.Budgeting.Goals;
using Janus.Application.Contracts.Budgeting.GoalTemplates;
using Janus.Application.Contracts.Persistence;
using Janus.Application.Ledgers;
using Janus.Domain.Models.Core.Aggregate.BudgetGoals;
using Janus.Domain.Models.Core.Aggregate.BudgetGoals.Enums;
using Janus.Domain.Models.Core.Aggregate.BudgetGoals.Repository;
using Janus.Domain.Models.Core.Aggregate.Ledgers.Enums;
using Janus.Domain.Models.Core.Aggregate.Ledgers.Repository;

namespace Janus.Application.Budgeting;

internal static class BudgetGoalHandlers
{
    internal static DateOnly TodayUtc() => DateOnly.FromDateTime(DateTime.UtcNow);
}

internal sealed class ListBudgetSavingsGoalsAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<ListBudgetSavingsGoalsQuery>
{
    public Task<AuthorizationResult> AuthorizeAsync(ListBudgetSavingsGoalsQuery request, CancellationToken cancellationToken) =>
        LedgerMembership.RequireRoleAsync(currentUser, members, request.LedgerId, cancellationToken,
            LedgerMemberRole.Owner, LedgerMemberRole.Editor, LedgerMemberRole.Viewer);
}

internal sealed class ListBudgetSavingsGoalsQueryHandler(IBudgetSavingsGoalRepository goals)
    : IQueryHandler<ListBudgetSavingsGoalsQuery, IReadOnlyList<Contracts.Budgeting.BudgetSavingsGoalDto>>
{
    public async Task<IReadOnlyList<Contracts.Budgeting.BudgetSavingsGoalDto>> HandleAsync(
        ListBudgetSavingsGoalsQuery request,
        CancellationToken cancellationToken)
    {
        var today = BudgetGoalHandlers.TodayUtc();
        var list = await goals.ListActiveForLedgerAsync(request.LedgerId, cancellationToken).ConfigureAwait(false);
        return list.Select(g => g.ToDto(today)).ToArray();
    }
}

internal sealed class CreateBudgetSavingsGoalAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<CreateBudgetSavingsGoalCommand>
{
    public Task<AuthorizationResult> AuthorizeAsync(CreateBudgetSavingsGoalCommand request, CancellationToken cancellationToken) =>
        LedgerMembership.RequireRoleAsync(currentUser, members, request.LedgerId, cancellationToken, LedgerMemberRole.Owner, LedgerMemberRole.Editor);
}

internal sealed class CreateBudgetSavingsGoalCommandHandler(
    ILedgerRepository ledgers,
    IBudgetSavingsGoalRepository goals,
    IJanusUnitOfWork unitOfWork) : ICommandHandler<CreateBudgetSavingsGoalCommand, Contracts.Budgeting.BudgetSavingsGoalDto>
{
    public async Task<Contracts.Budgeting.BudgetSavingsGoalDto> HandleAsync(CreateBudgetSavingsGoalCommand request, CancellationToken cancellationToken)
    {
        var ledger = await ledgers.GetByIdAsync(request.LedgerId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("Ledger", request.LedgerId);

        if (request.Kind == Contracts.Budgeting.BudgetSavingsGoalKindApi.EmergencyFund)
        {
            var existingEmergency = await goals.GetEmergencyFundAsync(request.LedgerId, cancellationToken).ConfigureAwait(false);
            if (existingEmergency is not null)
                throw new InvalidOperationException("Emergency fund goal already exists for this ledger.");
        }

        var duplicate = await goals.GetByNameAsync(request.LedgerId, request.Name, cancellationToken).ConfigureAwait(false);
        if (duplicate is not null)
            throw new InvalidOperationException("A goal with this name already exists.");

        var goal = BudgetSavingsGoal.Create(
            Guid.CreateVersion7(),
            request.LedgerId,
            request.Kind.ToDomain(),
            request.Name,
            request.TargetAmount,
            ledger.BaseCurrencyCode,
            request.SavedAmount,
            request.TargetDate,
            request.Priority,
            request.SortOrder,
            request.MonthlyContributionCap,
            request.GoalTemplateId);

        await goals.AddAsync(goal, cancellationToken).ConfigureAwait(false);
        await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return goal.ToDto(BudgetGoalHandlers.TodayUtc());
    }
}

internal sealed class UpdateBudgetSavingsGoalAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<UpdateBudgetSavingsGoalCommand>
{
    public Task<AuthorizationResult> AuthorizeAsync(UpdateBudgetSavingsGoalCommand request, CancellationToken cancellationToken) =>
        LedgerMembership.RequireRoleAsync(currentUser, members, request.LedgerId, cancellationToken, LedgerMemberRole.Owner, LedgerMemberRole.Editor);
}

internal sealed class UpdateBudgetSavingsGoalCommandHandler(
    IBudgetSavingsGoalRepository goals,
    IJanusUnitOfWork unitOfWork) : ICommandHandler<UpdateBudgetSavingsGoalCommand, Contracts.Budgeting.BudgetSavingsGoalDto>
{
    public async Task<Contracts.Budgeting.BudgetSavingsGoalDto> HandleAsync(UpdateBudgetSavingsGoalCommand request, CancellationToken cancellationToken)
    {
        var goal = await goals.GetByIdForUpdateAsync(request.LedgerId, request.GoalId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("BudgetSavingsGoal", request.GoalId);

        var incoming = BudgetSavingsGoal.Create(
            goal.Id,
            request.LedgerId,
            goal.Kind,
            request.Name,
            request.TargetAmount,
            goal.CurrencyCode,
            goal.SavedAmount,
            request.TargetDate,
            request.Priority,
            request.SortOrder,
            request.MonthlyContributionCap,
            goal.GoalTemplateId);
        goal.Update(incoming);
        await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return goal.ToDto(BudgetGoalHandlers.TodayUtc());
    }
}

internal sealed class DeleteBudgetSavingsGoalAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<DeleteBudgetSavingsGoalCommand>
{
    public Task<AuthorizationResult> AuthorizeAsync(DeleteBudgetSavingsGoalCommand request, CancellationToken cancellationToken) =>
        LedgerMembership.RequireRoleAsync(currentUser, members, request.LedgerId, cancellationToken, LedgerMemberRole.Owner, LedgerMemberRole.Editor);
}

internal sealed class DeleteBudgetSavingsGoalCommandHandler(
    IBudgetSavingsGoalRepository goals,
    IJanusUnitOfWork unitOfWork) : ICommandHandler<DeleteBudgetSavingsGoalCommand, bool>
{
    public async Task<bool> HandleAsync(DeleteBudgetSavingsGoalCommand request, CancellationToken cancellationToken)
    {
        var goal = await goals.GetByIdForUpdateAsync(request.LedgerId, request.GoalId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("BudgetSavingsGoal", request.GoalId);

        goal.Delete();
        await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}

internal sealed class AdjustBudgetSavingsGoalSavedAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<AdjustBudgetSavingsGoalSavedCommand>
{
    public Task<AuthorizationResult> AuthorizeAsync(AdjustBudgetSavingsGoalSavedCommand request, CancellationToken cancellationToken) =>
        LedgerMembership.RequireRoleAsync(currentUser, members, request.LedgerId, cancellationToken, LedgerMemberRole.Owner, LedgerMemberRole.Editor);
}

internal sealed class AdjustBudgetSavingsGoalSavedCommandHandler(
    IBudgetSavingsGoalRepository goals,
    IJanusUnitOfWork unitOfWork) : ICommandHandler<AdjustBudgetSavingsGoalSavedCommand, Contracts.Budgeting.BudgetSavingsGoalDto>
{
    public async Task<Contracts.Budgeting.BudgetSavingsGoalDto> HandleAsync(AdjustBudgetSavingsGoalSavedCommand request, CancellationToken cancellationToken)
    {
        var goal = await goals.GetByIdForUpdateAsync(request.LedgerId, request.GoalId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("BudgetSavingsGoal", request.GoalId);

        var incoming = BudgetSavingsGoal.Create(
            goal.Id,
            request.LedgerId,
            goal.Kind,
            goal.Name,
            goal.TargetAmount,
            goal.CurrencyCode,
            request.SavedAmount,
            goal.TargetDate,
            goal.Priority,
            goal.SortOrder,
            goal.MonthlyContributionCap,
            goal.GoalTemplateId);
        goal.Update(incoming);
        await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return goal.ToDto(BudgetGoalHandlers.TodayUtc());
    }
}

internal sealed class ListBudgetGoalTemplatesAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<ListBudgetGoalTemplatesQuery>
{
    public Task<AuthorizationResult> AuthorizeAsync(ListBudgetGoalTemplatesQuery request, CancellationToken cancellationToken) =>
        LedgerMembership.RequireRoleAsync(currentUser, members, request.LedgerId, cancellationToken,
            LedgerMemberRole.Owner, LedgerMemberRole.Editor, LedgerMemberRole.Viewer);
}

internal sealed class ListBudgetGoalTemplatesQueryHandler(IBudgetGoalTemplateRepository templates)
    : IQueryHandler<ListBudgetGoalTemplatesQuery, IReadOnlyList<Contracts.Budgeting.BudgetGoalTemplateDto>>
{
    public async Task<IReadOnlyList<Contracts.Budgeting.BudgetGoalTemplateDto>> HandleAsync(
        ListBudgetGoalTemplatesQuery request,
        CancellationToken cancellationToken)
    {
        var list = await templates.ListForLedgerAsync(request.LedgerId, cancellationToken).ConfigureAwait(false);
        return list.Select(t => t.ToDto()).ToArray();
    }
}

internal sealed class CreateBudgetGoalTemplateAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<CreateBudgetGoalTemplateCommand>
{
    public Task<AuthorizationResult> AuthorizeAsync(CreateBudgetGoalTemplateCommand request, CancellationToken cancellationToken) =>
        LedgerMembership.RequireRoleAsync(currentUser, members, request.LedgerId, cancellationToken, LedgerMemberRole.Owner, LedgerMemberRole.Editor);
}

internal sealed class CreateBudgetGoalTemplateCommandHandler(
    ILedgerRepository ledgers,
    IBudgetGoalTemplateRepository templates,
    IJanusUnitOfWork unitOfWork) : ICommandHandler<CreateBudgetGoalTemplateCommand, Contracts.Budgeting.BudgetGoalTemplateDto>
{
    public async Task<Contracts.Budgeting.BudgetGoalTemplateDto> HandleAsync(CreateBudgetGoalTemplateCommand request, CancellationToken cancellationToken)
    {
        _ = await ledgers.GetByIdAsync(request.LedgerId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("Ledger", request.LedgerId);

        var duplicate = await templates.GetByNameAsync(request.LedgerId, request.Name, cancellationToken).ConfigureAwait(false);
        if (duplicate is not null)
            throw new InvalidOperationException("A template with this name already exists.");

        var template = BudgetGoalTemplate.Create(
            Guid.CreateVersion7(),
            request.LedgerId,
            request.Name,
            request.Kind.ToDomain(),
            request.DefaultTargetAmount,
            request.DefaultPriority,
            request.SortOrder);

        await templates.AddAsync(template, cancellationToken).ConfigureAwait(false);
        await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return template.ToDto();
    }
}

internal sealed class CreateBudgetSavingsGoalFromTemplateAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<CreateBudgetSavingsGoalFromTemplateCommand>
{
    public Task<AuthorizationResult> AuthorizeAsync(CreateBudgetSavingsGoalFromTemplateCommand request, CancellationToken cancellationToken) =>
        LedgerMembership.RequireRoleAsync(currentUser, members, request.LedgerId, cancellationToken, LedgerMemberRole.Owner, LedgerMemberRole.Editor);
}

internal sealed class CreateBudgetSavingsGoalFromTemplateCommandHandler(
    ILedgerRepository ledgers,
    IBudgetGoalTemplateRepository templates,
    IBudgetSavingsGoalRepository goals,
    IJanusUnitOfWork unitOfWork) : ICommandHandler<CreateBudgetSavingsGoalFromTemplateCommand, Contracts.Budgeting.BudgetSavingsGoalDto>
{
    public async Task<Contracts.Budgeting.BudgetSavingsGoalDto> HandleAsync(
        CreateBudgetSavingsGoalFromTemplateCommand request,
        CancellationToken cancellationToken)
    {
        var ledger = await ledgers.GetByIdAsync(request.LedgerId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("Ledger", request.LedgerId);

        var template = await templates.GetByIdAsync(request.LedgerId, request.TemplateId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("BudgetGoalTemplate", request.TemplateId);

        var name = string.IsNullOrWhiteSpace(request.NameOverride) ? template.Name : request.NameOverride.Trim();
        var target = request.TargetAmountOverride ?? template.DefaultTargetAmount;

        var goal = BudgetSavingsGoal.Create(
            Guid.CreateVersion7(),
            request.LedgerId,
            template.Kind,
            name,
            target,
            ledger.BaseCurrencyCode,
            targetDate: request.TargetDate,
            priority: template.DefaultPriority,
            sortOrder: template.SortOrder,
            goalTemplateId: template.Id);

        await goals.AddAsync(goal, cancellationToken).ConfigureAwait(false);
        await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return goal.ToDto(BudgetGoalHandlers.TodayUtc());
    }
}