using Janus.Domain.Models.Core.Aggregate.LedgerRecurringRules;
using Janus.Domain.Models.Core.Aggregate.LedgerRecurringRules.Enums;
using Janus.Domain.Models.Core.Aggregate.LedgerRecurringRules.Repository;
using Microsoft.EntityFrameworkCore;

namespace Janus.Infrastructure.Persistence.EF.DbContexts.Repositories;

internal sealed class LedgerRecurringOccurrenceRepository(JanusDbContext dbContext) : ILedgerRecurringOccurrenceRepository
{
    public Task<LedgerRecurringOccurrence?> GetByIdAsync(Guid ledgerId, Guid occurrenceId, CancellationToken cancellationToken = default) =>
        dbContext.LedgerRecurringOccurrences.AsNoTracking()
            .FirstOrDefaultAsync(o => o.LedgerId == ledgerId && o.Id == occurrenceId, cancellationToken);

    public Task<LedgerRecurringOccurrence?> GetByIdForUpdateAsync(Guid ledgerId, Guid occurrenceId, CancellationToken cancellationToken = default) =>
        dbContext.LedgerRecurringOccurrences.FirstOrDefaultAsync(o => o.LedgerId == ledgerId && o.Id == occurrenceId, cancellationToken);

    public Task<LedgerRecurringOccurrence?> GetByRuleAndDateAsync(Guid ledgerId, Guid ruleId, DateOnly scheduledOn, CancellationToken cancellationToken = default) =>
        dbContext.LedgerRecurringOccurrences.AsNoTracking()
            .FirstOrDefaultAsync(o => o.LedgerId == ledgerId && o.RuleId == ruleId && o.ScheduledOn == scheduledOn, cancellationToken);

    public async Task<IReadOnlyList<LedgerRecurringOccurrence>> ListForRuleAsync(Guid ledgerId, Guid ruleId, CancellationToken cancellationToken = default) =>
        await dbContext.LedgerRecurringOccurrences.AsNoTracking()
            .Where(o => o.LedgerId == ledgerId && o.RuleId == ruleId)
            .OrderBy(o => o.ScheduledOn)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<LedgerRecurringOccurrence>> ListDuePendingAsync(DateOnly inclusiveThrough, CancellationToken cancellationToken = default) =>
        await dbContext.LedgerRecurringOccurrences
            .Where(o => o.Status == LedgerRecurringOccurrenceStatus.Pending && o.ScheduledOn <= inclusiveThrough)
            .OrderBy(o => o.ScheduledOn)
            .ToListAsync(cancellationToken);

    public Task AddAsync(LedgerRecurringOccurrence occurrence, CancellationToken cancellationToken = default) =>
        dbContext.LedgerRecurringOccurrences.AddAsync(occurrence, cancellationToken).AsTask();

    public async Task<bool> TryAddPendingAsync(LedgerRecurringOccurrence occurrence, CancellationToken cancellationToken = default)
    {
        var exists = await dbContext.LedgerRecurringOccurrences.AsNoTracking()
            .AnyAsync(o => o.LedgerId == occurrence.LedgerId && o.RuleId == occurrence.RuleId && o.ScheduledOn == occurrence.ScheduledOn, cancellationToken)
            .ConfigureAwait(false);
        if (exists)
            return false;

        try
        {
            await dbContext.LedgerRecurringOccurrences.AddAsync(occurrence, cancellationToken).ConfigureAwait(false);
            await dbContext.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            return true;
        }
        catch (DbUpdateException)
        {
            dbContext.Entry(occurrence).State = EntityState.Detached;
            return false;
        }
    }
}