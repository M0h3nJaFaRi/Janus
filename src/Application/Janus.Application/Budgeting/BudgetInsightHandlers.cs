using Common.Application.Cqrs.Abstractions.Queries.Handler;
using Common.Domain.Exceptions.Adapters;
using Janus.Application.Budgeting.Ports;
using Janus.Application.Contracts.Budgeting;
using Janus.Application.Planning.Ports;
using Janus.Domain.Models.Core.Aggregate.BudgetPeriods.Repository;
using Janus.Domain.Models.Core.Aggregate.Categories.Repository;
using Janus.Domain.Models.Core.Services;

namespace Janus.Application.Budgeting;

internal sealed class GetBudgetRebalancingSuggestionsQueryHandler(
    IBudgetPeriodRepository periods,
    IBudgetCategoryAllocationRepository allocations,
    IBudgetActivityReadModel activity,
    ITransactionCategoryRepository categories) : IQueryHandler<GetBudgetRebalancingSuggestionsQuery, IReadOnlyList<BudgetRebalancingSuggestionDto>>
{
    public async Task<IReadOnlyList<BudgetRebalancingSuggestionDto>> HandleAsync(
        GetBudgetRebalancingSuggestionsQuery request,
        CancellationToken cancellationToken)
    {
        var period = await periods.GetByIdAsync(request.LedgerId, request.BudgetPeriodId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("BudgetPeriod", request.BudgetPeriodId);

        var allocationRows = await allocations.ListForPeriodAsync(request.LedgerId, request.BudgetPeriodId, cancellationToken).ConfigureAwait(false);
        var spentByCategory = await activity.GetExpenseTotalsByCategoryAsync(
            request.LedgerId, period.StartOn, period.EndOn, cancellationToken).ConfigureAwait(false);

        var snapshots = new List<BudgetRebalancingSuggestionCalculator.CategorySnapshot>();
        foreach (var row in allocationRows)
        {
            var category = await categories.GetByIdAsync(request.LedgerId, row.CategoryId, cancellationToken).ConfigureAwait(false);
            spentByCategory.TryGetValue(row.CategoryId, out var spent);
            snapshots.Add(new BudgetRebalancingSuggestionCalculator.CategorySnapshot(
                row.CategoryId,
                category?.Name ?? row.CategoryId.ToString(),
                row.PlannedAmount + row.RolloverCarryIn,
                spent));
        }

        return BudgetRebalancingSuggestionCalculator.Suggest(snapshots)
            .Select(s => new BudgetRebalancingSuggestionDto(s.FromCategoryId, s.ToCategoryId, s.SuggestedMoveAmount, s.Rationale))
            .ToList();
    }
}

internal sealed class GetAgeOfMoneyQueryHandler(IPlanningInsightsReadModel insights)
    : IQueryHandler<GetAgeOfMoneyQuery, AgeOfMoneyDto>
{
    public async Task<AgeOfMoneyDto> HandleAsync(GetAgeOfMoneyQuery request, CancellationToken cancellationToken)
    {
        var (inflows, outflows) = await insights.ListCashFlowsAsync(
            request.LedgerId, request.FromInclusive, request.ToInclusive, cancellationToken).ConfigureAwait(false);
        var result = AgeOfMoneyCalculator.Compute(inflows, outflows);
        return new AgeOfMoneyDto(result.AgeOfMoneyDays, result.UnmatchedOutflow, result.UnmatchedInflow);
    }
}