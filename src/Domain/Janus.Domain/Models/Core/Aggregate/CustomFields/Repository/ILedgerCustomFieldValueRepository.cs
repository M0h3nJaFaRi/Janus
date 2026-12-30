namespace Janus.Domain.Models.Core.Aggregate.CustomFields.Repository;

/// <summary>
/// Persistence port for custom field values.
/// </summary>
public interface ILedgerCustomFieldValueRepository
{
    Task AddAsync(LedgerCustomFieldValue value, CancellationToken cancellationToken = default);

    Task<LedgerCustomFieldValue?> GetAsync(
        Guid ledgerId,
        Guid definitionId,
        Guid ledgerTransactionId,
        CancellationToken cancellationToken = default);

    Task<LedgerCustomFieldValue?> GetByIdForUpdateAsync(Guid ledgerId, Guid valueId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<LedgerCustomFieldValue>> ListForTransactionAsync(
        Guid ledgerId,
        Guid ledgerTransactionId,
        CancellationToken cancellationToken = default);
}