using Common.Application.Authorization.Abstraction;
using Common.Application.Authorization.Contracts;
using Common.Application.Cqrs.Abstractions.Commands.Handler;
using Common.Application.Cqrs.Abstractions.Queries.Handler;
using Common.Domain.Exceptions.Adapters;
using Janus.Application.Contracts.Budgeting;
using Janus.Application.Contracts.Budgeting.CreatePeriod;
using Janus.Application.Contracts.Budgeting.GetPeriod;
using Janus.Application.Contracts.Budgeting.GetSettings;
using Janus.Application.Contracts.Budgeting.ListPeriods;
using Janus.Application.Contracts.Budgeting.UpdateSettings;
using Janus.Application.Contracts.Budgeting.UpsertAllocation;
using Janus.Application.Contracts.Persistence;
using Janus.Application.Ledgers;
using Janus.Domain.Models.Core.Aggregate.BudgetLedgerSettings;
using Janus.Domain.Models.Core.Aggregate.BudgetLedgerSettings.Repository;
using Janus.Domain.Models.Core.Aggregate.BudgetPeriods;
using Janus.Domain.Models.Core.Aggregate.BudgetPeriods.Repository;
using Janus.Domain.Models.Core.Aggregate.Categories.Repository;
using Janus.Domain.Models.Core.Aggregate.Ledgers.Enums;
using Janus.Domain.Models.Core.Aggregate.Ledgers.Repository;

namespace Janus.Application.Budgeting;

internal sealed class GetBudgetLedgerSettingsAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<GetBudgetLedgerSettingsQuery>
{
    public Task<AuthorizationResult> AuthorizeAsync(GetBudgetLedgerSettingsQuery request, CancellationToken cancellationToken) =>
        LedgerMembership.RequireRoleAsync(
            currentUser, members, request.LedgerId, cancellationToken,
            LedgerMemberRole.Owner, LedgerMemberRole.Editor, LedgerMemberRole.Viewer);
}

internal sealed class GetBudgetLedgerSettingsQueryHandler(
    IBudgetLedgerSettingsRepository settings,
    ILedgerRepository ledgers) : IQueryHandler<GetBudgetLedgerSettingsQuery, BudgetLedgerSettingsDto>
{
    public async Task<BudgetLedgerSettingsDto> HandleAsync(GetBudgetLedgerSettingsQuery request, CancellationToken cancellationToken)
    {
        if (!await ledgers.ExistsAsync(request.LedgerId, cancellationToken).ConfigureAwait(false))
            throw new NotFoundException("Ledger", request.LedgerId);

        var row = await settings.GetByLedgerIdAsync(request.LedgerId, cancellationToken).ConfigureAwait(false);
        if (row is null)
        {
            row = BudgetLedgerSettings.Create(request.LedgerId, request.LedgerId);
        }

        return row.ToDto();
    }
}

internal sealed class UpdateBudgetLedgerSettingsAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<UpdateBudgetLedgerSettingsCommand>
{
    public Task<AuthorizationResult> AuthorizeAsync(UpdateBudgetLedgerSettingsCommand request, CancellationToken cancellationToken) =>
        LedgerMembership.RequireRoleAsync(currentUser, members, request.LedgerId, cancellationToken, LedgerMemberRole.Owner, LedgerMemberRole.Editor);
}

internal sealed class UpdateBudgetLedgerSettingsCommandHandler(
    ILedgerRepository ledgers,
    IBudgetLedgerSettingsRepository settings,
    IJanusUnitOfWork unitOfWork) : ICommandHandler<UpdateBudgetLedgerSettingsCommand, BudgetLedgerSettingsDto>
{
    public async Task<BudgetLedgerSettingsDto> HandleAsync(UpdateBudgetLedgerSettingsCommand request, CancellationToken cancellationToken)
    {
        if (!await ledgers.ExistsAsync(request.LedgerId, cancellationToken).ConfigureAwait(false))
            throw new NotFoundException("Ledger", request.LedgerId);

        var row = await settings.GetByLedgerIdForUpdateAsync(request.LedgerId, cancellationToken).ConfigureAwait(false);
        if (row is null)
        {
            row = BudgetLedgerSettings.Create(request.LedgerId, request.LedgerId, request.CalendarKind.ToDomain());
            await settings.AddAsync(row, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            var incoming = BudgetLedgerSettings.Create(
                request.LedgerId,
                request.LedgerId,
                request.CalendarKind.ToDomain(),
                row.EmergencyFundMonthlyBaseline,
                row.EmergencyFundTargetMonths,
                row.EmergencyFundGoalId);
            row.Update(incoming);
        }

        await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return row.ToDto();
    }
}

internal sealed class CreateBudgetPeriodAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<CreateBudgetPeriodCommand>
{
    public Task<AuthorizationResult> AuthorizeAsync(CreateBudgetPeriodCommand request, CancellationToken cancellationToken) =>
        LedgerMembership.RequireRoleAsync(currentUser, members, request.LedgerId, cancellationToken, LedgerMemberRole.Owner, LedgerMemberRole.Editor);
}

internal sealed class CreateBudgetPeriodCommandHandler(
    ILedgerRepository ledgers,
    IBudgetPeriodRepository periods,
    IJanusUnitOfWork unitOfWork) : ICommandHandler<CreateBudgetPeriodCommand, BudgetPeriodDto>
{
    public async Task<BudgetPeriodDto> HandleAsync(CreateBudgetPeriodCommand request, CancellationToken cancellationToken)
    {
        if (!await ledgers.ExistsAsync(request.LedgerId, cancellationToken).ConfigureAwait(false))
            throw new NotFoundException("Ledger", request.LedgerId);

        var existing = await periods.GetJalaliMonthAsync(request.LedgerId, request.JalaliYear, request.JalaliMonth, cancellationToken)
            .ConfigureAwait(false);
        if (existing is not null)
            return existing.ToDetailDto([]);

        var period = BudgetPeriod.CreateJalaliMonth(
            Guid.CreateVersion7(),
            request.LedgerId,
            request.JalaliYear,
            request.JalaliMonth);

        await periods.AddAsync(period, cancellationToken).ConfigureAwait(false);
        await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return period.ToDetailDto([]);
    }
}

internal sealed class ListBudgetPeriodsAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<ListBudgetPeriodsQuery>
{
    public Task<AuthorizationResult> AuthorizeAsync(ListBudgetPeriodsQuery request, CancellationToken cancellationToken) =>
        LedgerMembership.RequireRoleAsync(
            currentUser, members, request.LedgerId, cancellationToken,
            LedgerMemberRole.Owner, LedgerMemberRole.Editor, LedgerMemberRole.Viewer);
}

internal sealed class ListBudgetPeriodsQueryHandler(
    IBudgetPeriodRepository periods) : IQueryHandler<ListBudgetPeriodsQuery, IReadOnlyList<BudgetPeriodSummaryDto>>
{
    public async Task<IReadOnlyList<BudgetPeriodSummaryDto>> HandleAsync(ListBudgetPeriodsQuery request, CancellationToken cancellationToken)
    {
        var list = await periods.ListForLedgerAsync(request.LedgerId, cancellationToken).ConfigureAwait(false);
        return list.Select(p => p.ToSummaryDto()).ToArray();
    }
}

internal sealed class GetBudgetPeriodAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<GetBudgetPeriodQuery>
{
    public Task<AuthorizationResult> AuthorizeAsync(GetBudgetPeriodQuery request, CancellationToken cancellationToken) =>
        LedgerMembership.RequireRoleAsync(
            currentUser, members, request.LedgerId, cancellationToken,
            LedgerMemberRole.Owner, LedgerMemberRole.Editor, LedgerMemberRole.Viewer);
}

internal sealed class GetBudgetPeriodQueryHandler(
    IBudgetPeriodRepository periods,
    IBudgetCategoryAllocationRepository allocations) : IQueryHandler<GetBudgetPeriodQuery, BudgetPeriodDto>
{
    public async Task<BudgetPeriodDto> HandleAsync(GetBudgetPeriodQuery request, CancellationToken cancellationToken)
    {
        var period = await periods.GetByIdAsync(request.LedgerId, request.PeriodId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("BudgetPeriod", request.PeriodId);

        var allocs = await allocations.ListForPeriodAsync(request.LedgerId, request.PeriodId, cancellationToken).ConfigureAwait(false);
        return period.ToDetailDto(allocs);
    }
}

internal sealed class UpsertBudgetCategoryAllocationAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<UpsertBudgetCategoryAllocationCommand>
{
    public Task<AuthorizationResult> AuthorizeAsync(UpsertBudgetCategoryAllocationCommand request, CancellationToken cancellationToken) =>
        LedgerMembership.RequireRoleAsync(currentUser, members, request.LedgerId, cancellationToken, LedgerMemberRole.Owner, LedgerMemberRole.Editor);
}

internal sealed class UpsertBudgetCategoryAllocationCommandHandler(
    ILedgerRepository ledgers,
    IBudgetPeriodRepository periods,
    ITransactionCategoryRepository categories,
    IBudgetCategoryAllocationRepository allocations,
    IJanusUnitOfWork unitOfWork) : ICommandHandler<UpsertBudgetCategoryAllocationCommand, BudgetCategoryAllocationDto>
{
    public async Task<BudgetCategoryAllocationDto> HandleAsync(UpsertBudgetCategoryAllocationCommand request, CancellationToken cancellationToken)
    {
        var ledger = await ledgers.GetByIdAsync(request.LedgerId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("Ledger", request.LedgerId);

        _ = await periods.GetByIdAsync(request.LedgerId, request.PeriodId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("BudgetPeriod", request.PeriodId);

        _ = await categories.GetByIdAsync(request.LedgerId, request.CategoryId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("TransactionCategory", request.CategoryId);

        var existing = await allocations.GetByPeriodAndCategoryForUpdateAsync(
            request.LedgerId, request.PeriodId, request.CategoryId, cancellationToken).ConfigureAwait(false);

        if (existing is null)
        {
            var row = BudgetCategoryAllocation.Create(
                Guid.CreateVersion7(),
                request.LedgerId,
                request.PeriodId,
                request.CategoryId,
                request.PlannedAmount,
                ledger.BaseCurrencyCode,
                request.RolloverPolicy.ToDomain(),
                request.RolloverCarryIn);
            await allocations.AddAsync(row, cancellationToken).ConfigureAwait(false);
            await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            return row.ToDto();
        }

        var incoming = BudgetCategoryAllocation.Create(
            existing.Id,
            existing.LedgerId,
            existing.BudgetPeriodId,
            existing.CategoryId,
            request.PlannedAmount,
            existing.CurrencyCode,
            request.RolloverPolicy.ToDomain(),
            request.RolloverCarryIn);
        existing.Update(incoming);
        await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return existing.ToDto();
    }
}