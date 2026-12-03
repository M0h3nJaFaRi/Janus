using Janus.Domain.Models.Core.Aggregate.BudgetPeriods;

namespace Janus.Domain.Models.Core.Aggregate.BudgetPeriods.Repository;

/// <summary>
/// Persistence port for category allocations within periods.
/// </summary>
public interface IBudgetCategoryAllocationRepository
{
    Task<BudgetCategoryAllocation?> GetByPeriodAndCategoryAsync(
        Guid ledgerId,
        Guid budgetPeriodId,
        Guid categoryId,
        CancellationToken cancellationToken = default);

    Task<BudgetCategoryAllocation?> GetByPeriodAndCategoryForUpdateAsync(
        Guid ledgerId,
        Guid budgetPeriodId,
        Guid categoryId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<BudgetCategoryAllocation>> ListForPeriodAsync(
        Guid ledgerId,
        Guid budgetPeriodId,
        CancellationToken cancellationToken = default);

    Task AddAsync(BudgetCategoryAllocation allocation, CancellationToken cancellationToken = default);
}