using Janus.Domain.Models.Core.Aggregate.CustomFields;
using Janus.Domain.Models.Core.Aggregate.CustomFields.Enums;
using Janus.Domain.Models.Core.Aggregate.CustomFields.Repository;
using Microsoft.EntityFrameworkCore;

namespace Janus.Infrastructure.Persistence.EF.DbContexts.Repositories;

internal sealed class LedgerCustomFieldDefinitionRepository(JanusDbContext dbContext) : ILedgerCustomFieldDefinitionRepository
{
    public async Task AddAsync(LedgerCustomFieldDefinition definition, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(definition);
        await dbContext.LedgerCustomFieldDefinitions.AddAsync(definition, cancellationToken).ConfigureAwait(false);
    }

    public Task<LedgerCustomFieldDefinition?> GetByIdAsync(Guid ledgerId, Guid definitionId, CancellationToken cancellationToken = default) =>
        dbContext.LedgerCustomFieldDefinitions.AsNoTracking()
            .FirstOrDefaultAsync(d => d.LedgerId == ledgerId && d.Id == definitionId, cancellationToken);

    public Task<LedgerCustomFieldDefinition?> GetByIdForUpdateAsync(Guid ledgerId, Guid definitionId, CancellationToken cancellationToken = default) =>
        dbContext.LedgerCustomFieldDefinitions
            .FirstOrDefaultAsync(d => d.LedgerId == ledgerId && d.Id == definitionId, cancellationToken);

    public Task<LedgerCustomFieldDefinition?> GetByNameAsync(Guid ledgerId, string name, CancellationToken cancellationToken = default) =>
        dbContext.LedgerCustomFieldDefinitions.AsNoTracking()
            .FirstOrDefaultAsync(d => d.LedgerId == ledgerId && d.Name == name.Trim(), cancellationToken);

    public async Task<IReadOnlyList<LedgerCustomFieldDefinition>> ListAsync(
        Guid ledgerId,
        CustomFieldAppliesTo? appliesTo,
        CancellationToken cancellationToken = default) =>
        await dbContext.LedgerCustomFieldDefinitions.AsNoTracking()
            .Where(d => d.LedgerId == ledgerId && (appliesTo == null || d.AppliesTo == appliesTo))
            .OrderBy(d => d.Name)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);
}