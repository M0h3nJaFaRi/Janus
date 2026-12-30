using Common.Domain.Core;
using Common.Domain.Events;
using Janus.Domain.Models.Core.Abstractions;
using Janus.Domain.Models.Core.Aggregate.CustomFields.Events;
using Janus.Domain.Models.Core.Services.CustomFields;

namespace Janus.Domain.Models.Core.Aggregate.CustomFields;

/// <summary>
/// Typed value for a custom field on a ledger transaction (LED-13).
/// </summary>
public sealed class LedgerCustomFieldValue : AggregateRoot<Guid>, ILedgerScoped
{
    /// <summary>
    /// EF Core materialization only.
    /// </summary>
    private LedgerCustomFieldValue()
    {
    }

    private LedgerCustomFieldValue(Guid id, ulong? createdBy) : base(id, createdBy)
    {
    }

    /// <inheritdoc />
    public Guid LedgerId { get; private set; }

    /// <summary>Parent field definition.</summary>
    public Guid DefinitionId { get; private set; }

    /// <summary>Transaction receiving the value.</summary>
    public Guid LedgerTransactionId { get; private set; }

    /// <summary>Text storage.</summary>
    public string? ValueText { get; private set; }

    /// <summary>Numeric storage.</summary>
    public decimal? ValueNumber { get; private set; }

    /// <summary>Boolean storage.</summary>
    public bool? ValueBoolean { get; private set; }

    /// <summary>Date storage.</summary>
    public DateOnly? ValueDate { get; private set; }

    /// <summary>SingleSelect option key.</summary>
    public string? ValueOptionKey { get; private set; }

    /// <summary>
    /// Creates a new value row.
    /// </summary>
    public static LedgerCustomFieldValue Create(
        Guid id,
        Guid ledgerId,
        Guid definitionId,
        Guid ledgerTransactionId,
        LedgerCustomFieldDefinition definition,
        CustomFieldValueInput input,
        ulong? createdBy = null,
        DateTimeOffset occurredAtUtc = default)
    {
        ArgumentNullException.ThrowIfNull(definition);
        if (definition.Id != definitionId || definition.LedgerId != ledgerId)
            throw new ArgumentException("Definition does not belong to the ledger.", nameof(definition));

        var at = DomainEventTiming.Resolve(occurredAtUtc);
        var normalized = CustomFieldValueNormalizer.Normalize(definition, input);

        var row = new LedgerCustomFieldValue(id, createdBy);
        row.SetLedgerId(ledgerId);
        row.SetDefinitionId(definitionId);
        row.SetLedgerTransactionId(ledgerTransactionId);
        row.ApplyNormalized(normalized);

        row.RaiseDomainEvent(new LedgerCustomFieldValueUpsertedEvent(ledgerId, row.Id, at));
        return row;
    }

    /// <summary>
    /// Updates the typed payload.
    /// </summary>
    public void Upsert(
        LedgerCustomFieldDefinition definition,
        CustomFieldValueInput input,
        ulong? modifiedBy = null,
        DateTimeOffset occurredAtUtc = default)
    {
        ArgumentNullException.ThrowIfNull(definition);
        if (definition.Id != DefinitionId || definition.LedgerId != LedgerId)
            throw new ArgumentException("Definition does not match this value.", nameof(definition));

        var normalized = CustomFieldValueNormalizer.Normalize(definition, input);
        ApplyNormalized(normalized);
        Touch(modifiedBy);
        RaiseDomainEvent(new LedgerCustomFieldValueUpsertedEvent(LedgerId, Id, DomainEventTiming.Resolve(occurredAtUtc)));
    }

    /// <summary>
    /// Clears the value (soft delete).
    /// </summary>
    public void Clear(ulong? deletedBy = null, DateTimeOffset occurredAtUtc = default)
    {
        MarkAsRemoved(deletedBy);
        RaiseDomainEvent(new LedgerCustomFieldValueDeletedEvent(LedgerId, Id, DomainEventTiming.Resolve(occurredAtUtc)));
    }

    internal LedgerCustomFieldValue SetLedgerId(Guid ledgerId)
    {
        LedgerId = ledgerId;
        return this;
    }

    internal LedgerCustomFieldValue SetDefinitionId(Guid definitionId)
    {
        DefinitionId = definitionId;
        return this;
    }

    internal LedgerCustomFieldValue SetLedgerTransactionId(Guid ledgerTransactionId)
    {
        LedgerTransactionId = ledgerTransactionId;
        return this;
    }

    internal void ApplyNormalized(CustomFieldValueNormalizer.NormalizedValue normalized)
    {
        ValueText = normalized.Text;
        ValueNumber = normalized.Number;
        ValueBoolean = normalized.Boolean;
        ValueDate = normalized.Date;
        ValueOptionKey = normalized.OptionKey;
    }
}