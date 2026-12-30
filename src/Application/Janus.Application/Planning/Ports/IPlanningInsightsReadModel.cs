using Janus.Domain.Models.Core.Aggregate.LedgerTransactions.Enums;
using Janus.Domain.Models.Core.Services;

namespace Janus.Application.Planning.Ports;

public interface IPlanningInsightsReadModel
{
    Task<decimal> GetProjectExpenseTotalAsync(Guid ledgerId, Guid projectId, CancellationToken cancellationToken);

    Task<(IReadOnlyList<AgeOfMoneyCalculator.Flow> Inflows, IReadOnlyList<AgeOfMoneyCalculator.Flow> Outflows)> ListCashFlowsAsync(
        Guid ledgerId,
        DateOnly fromInclusive,
        DateOnly toInclusive,
        CancellationToken cancellationToken);

    Task<(decimal Income, decimal Expense)> GetPeriodTotalsAsync(
        Guid ledgerId,
        DateOnly fromInclusive,
        DateOnly toInclusive,
        CancellationToken cancellationToken);
}