using Janus.Domain.Models.Core.Aggregate.ExpenseShares;

namespace Janus.Domain.Models.Core.Aggregate.ExpenseShares.Repository;

public interface ILedgerExpenseSettlementRepository
{
    Task<IReadOnlyList<LedgerExpenseSettlement>> ListByLedgerAsync(
        Guid ledgerId,
        CancellationToken cancellationToken = default);

    Task AddAsync(LedgerExpenseSettlement settlement, CancellationToken cancellationToken = default);
}