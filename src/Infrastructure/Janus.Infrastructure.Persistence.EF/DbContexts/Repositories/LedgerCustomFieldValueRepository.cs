using Janus.Domain.Models.Core.Aggregate.CustomFields;
using Janus.Domain.Models.Core.Aggregate.CustomFields.Repository;
using Microsoft.EntityFrameworkCore;

namespace Janus.Infrastructure.Persistence.EF.DbContexts.Repositories;

internal sealed class LedgerCustomFieldValueRepository(JanusDbContext dbContext) : ILedgerCustomFieldValueRepository
{
    public async Task AddAsync(LedgerCustomFieldValue value, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(value);
        await dbContext.LedgerCustomFieldValues.AddAsync(value, cancellationToken).ConfigureAwait(false);
    }

    public Task<LedgerCustomFieldValue?> GetAsync(
        Guid ledgerId,
        Guid definitionId,
        Guid ledgerTransactionId,
        CancellationToken cancellationToken = default) =>
        dbContext.LedgerCustomFieldValues.AsNoTracking()
            .FirstOrDefaultAsync(
                v => v.LedgerId == ledgerId
                    && v.DefinitionId == definitionId
                    && v.LedgerTransactionId == ledgerTransactionId,
                cancellationToken);

    public Task<LedgerCustomFieldValue?> GetByIdForUpdateAsync(Guid ledgerId, Guid valueId, CancellationToken cancellationToken = default) =>
        dbContext.LedgerCustomFieldValues
            .FirstOrDefaultAsync(v => v.LedgerId == ledgerId && v.Id == valueId, cancellationToken);

    public async Task<IReadOnlyList<LedgerCustomFieldValue>> ListForTransactionAsync(
        Guid ledgerId,
        Guid ledgerTransactionId,
        CancellationToken cancellationToken = default) =>
        await dbContext.LedgerCustomFieldValues.AsNoTracking()
            .Where(v => v.LedgerId == ledgerId && v.LedgerTransactionId == ledgerTransactionId)
            .OrderBy(v => v.DefinitionId)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);
}