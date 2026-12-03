using Janus.Domain.Models.Core.Aggregate.BudgetGoals;

namespace Janus.Domain.Models.Core.Aggregate.BudgetGoals.Repository;

/// <summary>Persistence port for goal period contributions.</summary>
public interface IBudgetGoalPeriodContributionRepository
{
    Task<BudgetGoalPeriodContribution?> GetForPeriodAndGoalForUpdateAsync(
        Guid ledgerId,
        Guid budgetPeriodId,
        Guid goalId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<BudgetGoalPeriodContribution>> ListForPeriodAsync(
        Guid ledgerId,
        Guid budgetPeriodId,
        CancellationToken cancellationToken = default);

    Task AddAsync(BudgetGoalPeriodContribution contribution, CancellationToken cancellationToken = default);
}