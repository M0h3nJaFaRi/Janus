using Janus.Domain.Models.Core.Aggregate.ExpenseShares;

namespace Janus.Domain.Models.Core.Aggregate.ExpenseShares.Repository;

public interface ILedgerExpenseShareRepository
{
    Task<LedgerExpenseShare?> GetByIdAsync(Guid ledgerId, Guid expenseShareId, CancellationToken cancellationToken = default);

    Task<LedgerExpenseShare?> GetByIdForUpdateAsync(Guid ledgerId, Guid expenseShareId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<LedgerExpenseShare>> ListByLedgerAsync(
        Guid ledgerId,
        bool includeSettled,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<LedgerExpenseShare>> ListUnsettledByLedgerAsync(
        Guid ledgerId,
        CancellationToken cancellationToken = default);

    Task AddAsync(LedgerExpenseShare share, CancellationToken cancellationToken = default);
}