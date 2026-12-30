using Janus.Application.Contracts.CustomFields;
using Janus.Application.Contracts.CustomFields.Enums;
using Janus.Domain.Models.Core.Aggregate.CustomFields;
using Janus.Domain.Models.Core.Aggregate.CustomFields.Enums;
using Janus.Domain.Models.Core.Services.CustomFields;

namespace Janus.Application.CustomFields;

internal static class CustomFieldMapping
{
    internal static LedgerCustomFieldDefinitionDto ToDto(this LedgerCustomFieldDefinition definition) =>
        new(
            definition.Id,
            definition.LedgerId,
            definition.Name,
            ToApi(definition.ValueType),
            ToApi(definition.AppliesTo),
            definition.GetSelectOptions());

    internal static LedgerCustomFieldValueDto ToDto(this LedgerCustomFieldValue value) =>
        new(
            value.Id,
            value.LedgerId,
            value.DefinitionId,
            value.LedgerTransactionId,
            value.ValueText,
            value.ValueNumber,
            value.ValueBoolean,
            value.ValueDate,
            value.ValueOptionKey);

    internal static CustomFieldValueInput ToInput(CustomFieldValuePayloadDto dto) =>
        new()
        {
            Text = dto.Text,
            Number = dto.Number,
            Boolean = dto.Boolean,
            Date = dto.Date,
            OptionKey = dto.OptionKey,
        };

    internal static CustomFieldValueType ToDomain(CustomFieldValueTypeApi api) =>
        (CustomFieldValueType)(byte)api;

    internal static CustomFieldAppliesTo ToDomain(CustomFieldAppliesToApi api) =>
        (CustomFieldAppliesTo)(byte)api;

    internal static CustomFieldAppliesTo? ToDomain(CustomFieldAppliesToApi? api) =>
        api is null ? null : ToDomain(api.Value);

    internal static CustomFieldValueTypeApi ToApi(CustomFieldValueType domain) =>
        (CustomFieldValueTypeApi)(byte)domain;

    internal static CustomFieldAppliesToApi ToApi(CustomFieldAppliesTo domain) =>
        (CustomFieldAppliesToApi)(byte)domain;
}