using Common.Application.Authorization.Abstraction;
using Common.Application.Authorization.Contracts;
using Common.Application.Cqrs.Abstractions.Queries.Handler;
using Common.Domain.Exceptions.Adapters;
using Janus.Application.Budgeting.Ports;
using Janus.Application.Contracts.Budgeting;
using Janus.Application.Contracts.Budgeting.GetProgress;
using Janus.Application.Ledgers;
using Janus.Domain.Models.Core.Aggregate.BudgetEnvelopes.Repository;
using Janus.Domain.Models.Core.Aggregate.BudgetPeriods.Repository;
using Janus.Domain.Models.Core.Aggregate.Ledgers.Enums;
using Janus.Domain.Models.Core.Aggregate.Ledgers.Repository;
using Janus.Domain.Models.Core.Services;

namespace Janus.Application.Budgeting;

internal sealed class GetBudgetPeriodProgressAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<GetBudgetPeriodProgressQuery>
{
    public Task<AuthorizationResult> AuthorizeAsync(GetBudgetPeriodProgressQuery request, CancellationToken cancellationToken) =>
        LedgerMembership.RequireRoleAsync(
            currentUser, members, request.LedgerId, cancellationToken,
            LedgerMemberRole.Owner, LedgerMemberRole.Editor, LedgerMemberRole.Viewer);
}

internal sealed class GetBudgetPeriodProgressQueryHandler(
    IBudgetPeriodRepository periods,
    IBudgetCategoryAllocationRepository allocations,
    IBudgetEnvelopeRepository envelopes,
    IBudgetEnvelopeFundingRepository envelopeFunding,
    IBudgetActivityReadModel activity) : IQueryHandler<GetBudgetPeriodProgressQuery, BudgetPeriodProgressDto>
{
    public async Task<BudgetPeriodProgressDto> HandleAsync(
        GetBudgetPeriodProgressQuery request,
        CancellationToken cancellationToken)
    {
        var period = await periods.GetByIdAsync(request.LedgerId, request.PeriodId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("BudgetPeriod", request.PeriodId);

        var categoryAllocations = await allocations.ListForPeriodAsync(request.LedgerId, request.PeriodId, cancellationToken)
            .ConfigureAwait(false);

        var expenseByCategory = await activity.GetExpenseTotalsByCategoryAsync(
            request.LedgerId,
            period.StartOn,
            period.EndOn,
            cancellationToken).ConfigureAwait(false);

        var categoryProgress = categoryAllocations
            .Select(a =>
            {
                expenseByCategory.TryGetValue(a.CategoryId, out var activityAmount);
                var snapshot = BudgetCategoryProgressCalculator.ComputeCategoryProgress(
                    a.PlannedAmount,
                    a.RolloverCarryIn,
                    activityAmount);
                return new CategoryBudgetProgressDto(
                    a.CategoryId,
                    a.Id,
                    a.PlannedAmount,
                    a.RolloverCarryIn,
                    snapshot.EffectiveCeiling,
                    snapshot.ActivityAmount,
                    snapshot.Remaining,
                    snapshot.ProgressPercent,
                    snapshot.IsOverCap,
                    a.CurrencyCode);
            })
            .ToArray();

        var ledgerEnvelopes = await envelopes.ListForLedgerAsync(request.LedgerId, cancellationToken).ConfigureAwait(false);
        var fundings = await envelopeFunding.ListForPeriodAsync(request.LedgerId, request.PeriodId, cancellationToken)
            .ConfigureAwait(false);
        var fundingByEnvelope = fundings.ToDictionary(f => f.BudgetEnvelopeId);

        var envelopeProgress = ledgerEnvelopes
            .Select(e =>
            {
                fundingByEnvelope.TryGetValue(e.Id, out var fund);
                var assigned = fund?.AssignedAmount ?? 0m;
                var currency = fund?.CurrencyCode ?? string.Empty;
                var activityAmount = e.CategoryId is Guid categoryId && expenseByCategory.TryGetValue(categoryId, out var total)
                    ? total
                    : 0m;
                var snapshot = BudgetCategoryProgressCalculator.ComputeEnvelopeProgress(assigned, activityAmount);

                return new EnvelopeBudgetProgressDto(
                    e.Id,
                    e.Name,
                    e.CategoryId,
                    snapshot.AssignedAmount,
                    snapshot.ActivityAmount,
                    snapshot.Available,
                    snapshot.ProgressPercent,
                    snapshot.IsOverAssigned,
                    currency);
            })
            .ToArray();

        return new BudgetPeriodProgressDto(
            period.Id,
            period.LedgerId,
            period.StartOn,
            period.EndOn,
            BudgetCategoryProgressCalculator.DefaultCapWarningThresholdPercents,
            categoryProgress,
            envelopeProgress);
    }
}