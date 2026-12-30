using Common.Domain.Core;
using Common.Domain.Events;
using Janus.Domain.Models.Core.Abstractions;
using Janus.Domain.Models.Core.Aggregate.CustomFields.Enums;
using Janus.Domain.Models.Core.Aggregate.CustomFields.Events;

namespace Janus.Domain.Models.Core.Aggregate.CustomFields;

/// <summary>
/// Per-ledger custom field schema (LED-13).
/// </summary>
public sealed class LedgerCustomFieldDefinition : AggregateRoot<Guid>, ILedgerScoped
{
    /// <summary>
    /// EF Core materialization only.
    /// </summary>
    private LedgerCustomFieldDefinition()
    {
        Name = null!;
        SelectOptionsJson = "[]";
    }

    private LedgerCustomFieldDefinition(Guid id, ulong? createdBy) : base(id, createdBy)
    {
        Name = null!;
        SelectOptionsJson = "[]";
    }

    /// <inheritdoc />
    public Guid LedgerId { get; private set; }

    /// <summary>Display name unique per ledger (case-sensitive trim).</summary>
    public string Name { get; private set; }

    /// <summary>Value type enforced on stored values.</summary>
    public CustomFieldValueType ValueType { get; private set; }

    /// <summary>Target entity for values.</summary>
    public CustomFieldAppliesTo AppliesTo { get; private set; }

    /// <summary>JSON array of option keys/labels for SingleSelect (max 32 options).</summary>
    public string SelectOptionsJson { get; private set; }

    /// <summary>
    /// Creates a custom field definition.
    /// </summary>
    public static LedgerCustomFieldDefinition Create(
        Guid id,
        Guid ledgerId,
        string name,
        CustomFieldValueType valueType,
        CustomFieldAppliesTo appliesTo,
        IReadOnlyList<string> selectOptions,
        ulong? createdBy = null,
        DateTimeOffset occurredAtUtc = default)
    {
        var at = DomainEventTiming.Resolve(occurredAtUtc);

        var definition = new LedgerCustomFieldDefinition(id, createdBy);
        definition.SetLedgerId(ledgerId);
        definition.SetName(name);
        definition.SetValueType(valueType);
        definition.SetAppliesTo(appliesTo);
        definition.SetSelectOptions(selectOptions, valueType);

        definition.RaiseDomainEvent(new LedgerCustomFieldDefinitionCreatedEvent(definition.LedgerId, definition.Id, at));
        return definition;
    }

    /// <summary>
    /// Updates editable metadata.
    /// </summary>
    public void Update(
        string name,
        IReadOnlyList<string> selectOptions,
        ulong? modifiedBy = null,
        DateTimeOffset occurredAtUtc = default)
    {
        var renamed = SetName(name);
        var optionsChanged = SetSelectOptions(selectOptions, ValueType);

        if (!renamed && !optionsChanged)
            return;

        Touch(modifiedBy);
        RaiseDomainEvent(new LedgerCustomFieldDefinitionEditedEvent(LedgerId, Id, DomainEventTiming.Resolve(occurredAtUtc)));
    }

    /// <summary>
    /// Soft-deletes the definition.
    /// </summary>
    public void Delete(ulong? deletedBy = null, DateTimeOffset occurredAtUtc = default)
    {
        MarkAsRemoved(deletedBy);
        RaiseDomainEvent(new LedgerCustomFieldDefinitionDeletedEvent(LedgerId, Id, DomainEventTiming.Resolve(occurredAtUtc)));
    }

    /// <summary>
    /// Returns true when <paramref name="optionKey"/> is allowed for SingleSelect fields.
    /// </summary>
    public bool ContainsOption(string optionKey) =>
        ValueType != CustomFieldValueType.SingleSelect
        || GetSelectOptions().Contains(optionKey, StringComparer.Ordinal);

    /// <summary>
    /// Parsed select option keys in display order.
    /// </summary>
    public IReadOnlyList<string> GetSelectOptions() =>
        CustomFieldSelectOptions.Parse(SelectOptionsJson);

    internal LedgerCustomFieldDefinition SetLedgerId(Guid ledgerId)
    {
        LedgerId = ledgerId;
        return this;
    }

    internal bool SetName(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        var trimmed = name.Trim();
        if (Name == trimmed)
            return false;

        if (trimmed.Length > 128)
            throw new ArgumentException("Name cannot exceed 128 characters.", nameof(name));

        Name = trimmed;
        return true;
    }

    internal void SetValueType(CustomFieldValueType valueType)
    {
        ValueType = valueType;
    }

    internal void SetAppliesTo(CustomFieldAppliesTo appliesTo)
    {
        AppliesTo = appliesTo;
    }

    internal bool SetSelectOptions(IReadOnlyList<string> selectOptions, CustomFieldValueType valueType)
    {
        var json = CustomFieldSelectOptions.Serialize(selectOptions, valueType);
        if (SelectOptionsJson == json)
            return false;

        SelectOptionsJson = json;
        return true;
    }
}

/// <summary>
/// Serializes select options for SingleSelect fields.
/// </summary>
internal static class CustomFieldSelectOptions
{
    private const int MaxOptions = 32;

    public static string Serialize(IReadOnlyList<string> options, CustomFieldValueType valueType)
    {
        if (valueType != CustomFieldValueType.SingleSelect)
            return "[]";

        ArgumentNullException.ThrowIfNull(options);
        if (options.Count == 0)
            throw new ArgumentException("SingleSelect fields require at least one option.", nameof(options));

        if (options.Count > MaxOptions)
            throw new ArgumentException($"At most {MaxOptions} select options are allowed.", nameof(options));

        var normalized = options
            .Select(o =>
            {
                if (string.IsNullOrWhiteSpace(o))
                    throw new ArgumentException("Select option cannot be empty.", nameof(options));

                var key = o.Trim();
                if (key.Length > 64)
                    throw new ArgumentException("Select option cannot exceed 64 characters.", nameof(options));

                return key;
            })
            .Distinct(StringComparer.Ordinal)
            .ToList();

        if (normalized.Count != options.Count)
            throw new ArgumentException("Select options must be unique.", nameof(options));

        return System.Text.Json.JsonSerializer.Serialize(normalized);
    }

    public static IReadOnlyList<string> Parse(string json)
    {
        if (string.IsNullOrWhiteSpace(json))
            return [];

        return System.Text.Json.JsonSerializer.Deserialize<List<string>>(json) ?? [];
    }
}