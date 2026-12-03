using Janus.Domain.Models.Core.Aggregate.BudgetLedgerSettings;

namespace Janus.Domain.Models.Core.Aggregate.BudgetLedgerSettings.Repository;

/// <summary>
/// Persistence port for per-ledger budget settings.
/// </summary>
public interface IBudgetLedgerSettingsRepository
{
    Task<BudgetLedgerSettings?> GetByLedgerIdAsync(Guid ledgerId, CancellationToken cancellationToken = default);

    Task<BudgetLedgerSettings?> GetByLedgerIdForUpdateAsync(Guid ledgerId, CancellationToken cancellationToken = default);

    Task AddAsync(BudgetLedgerSettings settings, CancellationToken cancellationToken = default);
}