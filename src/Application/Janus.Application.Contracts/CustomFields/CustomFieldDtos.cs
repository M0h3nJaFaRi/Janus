using Janus.Application.Contracts.CustomFields.Enums;

namespace Janus.Application.Contracts.CustomFields;

/// <summary>
/// Custom field definition response.
/// </summary>
public sealed record LedgerCustomFieldDefinitionDto(
    Guid Id,
    Guid LedgerId,
    string Name,
    CustomFieldValueTypeApi ValueType,
    CustomFieldAppliesToApi AppliesTo,
    IReadOnlyList<string> SelectOptions);

/// <summary>
/// Stored custom field value response.
/// </summary>
public sealed record LedgerCustomFieldValueDto(
    Guid Id,
    Guid LedgerId,
    Guid DefinitionId,
    Guid LedgerTransactionId,
    string? Text,
    decimal? Number,
    bool? Boolean,
    DateOnly? Date,
    string? OptionKey);

/// <summary>
/// Value payload for upsert APIs.
/// </summary>
public sealed record CustomFieldValuePayloadDto(
    string? Text,
    decimal? Number,
    bool? Boolean,
    DateOnly? Date,
    string? OptionKey);