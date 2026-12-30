using Janus.Domain.Models.Core.Aggregate.CustomFields.Enums;

namespace Janus.Domain.Models.Core.Aggregate.CustomFields.Repository;

/// <summary>
/// Persistence port for custom field definitions.
/// </summary>
public interface ILedgerCustomFieldDefinitionRepository
{
    Task AddAsync(LedgerCustomFieldDefinition definition, CancellationToken cancellationToken = default);

    Task<LedgerCustomFieldDefinition?> GetByIdAsync(Guid ledgerId, Guid definitionId, CancellationToken cancellationToken = default);

    Task<LedgerCustomFieldDefinition?> GetByIdForUpdateAsync(Guid ledgerId, Guid definitionId, CancellationToken cancellationToken = default);

    Task<LedgerCustomFieldDefinition?> GetByNameAsync(Guid ledgerId, string name, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<LedgerCustomFieldDefinition>> ListAsync(
        Guid ledgerId,
        CustomFieldAppliesTo? appliesTo,
        CancellationToken cancellationToken = default);
}