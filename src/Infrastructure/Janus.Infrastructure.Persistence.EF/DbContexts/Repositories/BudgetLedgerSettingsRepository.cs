using Janus.Domain.Models.Core.Aggregate.BudgetLedgerSettings;
using Janus.Domain.Models.Core.Aggregate.BudgetLedgerSettings.Repository;
using Microsoft.EntityFrameworkCore;

namespace Janus.Infrastructure.Persistence.EF.DbContexts.Repositories;

internal sealed class BudgetLedgerSettingsRepository(JanusDbContext dbContext) : IBudgetLedgerSettingsRepository
{
    public Task<BudgetLedgerSettings?> GetByLedgerIdAsync(Guid ledgerId, CancellationToken cancellationToken = default) =>
        dbContext.BudgetLedgerSettings.AsNoTracking()
            .FirstOrDefaultAsync(s => s.LedgerId == ledgerId, cancellationToken);

    public Task<BudgetLedgerSettings?> GetByLedgerIdForUpdateAsync(Guid ledgerId, CancellationToken cancellationToken = default) =>
        dbContext.BudgetLedgerSettings.FirstOrDefaultAsync(s => s.LedgerId == ledgerId, cancellationToken);

    public async Task AddAsync(BudgetLedgerSettings settings, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(settings);
        await dbContext.BudgetLedgerSettings.AddAsync(settings, cancellationToken);
    }
}