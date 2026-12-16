using System.Text.Json;
using Janus.Domain.Models.Core.Aggregate.Ingestion.Enums;
using Janus.Domain.Models.Core.Aggregate.Ingestion.ValueObjects;

namespace Janus.Domain.Models.Core.Services;

/// <summary>Parses ADR 0014 JSON rule definitions (schema v1).</summary>
public static class IngestionRuleDefinitionParser
{
    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        ReadCommentHandling = JsonCommentHandling.Skip,
        AllowTrailingCommas = true,
    };

    public static IngestionRuleDefinition Parse(string definitionJson)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(definitionJson);

        using var document = JsonDocument.Parse(definitionJson);
        var root = document.RootElement;

        if (!root.TryGetProperty("schemaVersion", out var schemaEl) || !schemaEl.TryGetInt32(out var schemaVersion))
            throw new ArgumentException("definition_json requires schemaVersion.");

        if (!root.TryGetProperty("conditions", out var conditionsEl))
            throw new ArgumentException("definition_json requires conditions.");

        if (!root.TryGetProperty("actions", out var actionsEl) || actionsEl.ValueKind != JsonValueKind.Array)
            throw new ArgumentException("definition_json requires actions array.");

        var condition = ParseConditionNode(conditionsEl);
        var actions = actionsEl.EnumerateArray().Select(ParseAction).ToList();

        if (actions.Count == 0)
            throw new ArgumentException("At least one action is required.");

        return new IngestionRuleDefinition(schemaVersion, condition, actions);
    }

    private static IngestionRuleConditionNode ParseConditionNode(JsonElement element)
    {
        if (!element.TryGetProperty("type", out var typeEl))
            throw new ArgumentException("Condition node requires type.");

        var type = typeEl.GetString()?.ToLowerInvariant();
        return type switch
        {
            "and" => ParseGroup(matchAll: true, element),
            "or" => ParseGroup(matchAll: false, element),
            "compare" => ParseCompare(element),
            _ => throw new ArgumentException($"Unknown condition type '{type}'.")
        };
    }

    private static IngestionRuleConditionGroup ParseGroup(bool matchAll, JsonElement element)
    {
        if (!element.TryGetProperty("children", out var childrenEl) || childrenEl.ValueKind != JsonValueKind.Array)
            throw new ArgumentException("Group conditions require children array.");

        var children = childrenEl.EnumerateArray().Select(ParseConditionNode).ToList();
        return new IngestionRuleConditionGroup(matchAll, children);
    }

    private static IngestionRuleConditionCompare ParseCompare(JsonElement element)
    {
        var field = ParseEnum<IngestionRuleConditionField>(element, "field");
        var op = ParseEnum<IngestionRuleConditionOperator>(element, "op");
        var value = element.GetProperty("value").GetString() ?? throw new ArgumentException("compare requires value.");
        return new IngestionRuleConditionCompare(field, op, value);
    }

    private static IngestionRuleActionSpec ParseAction(JsonElement element)
    {
        var type = ParseEnum<IngestionRuleActionType>(element, "type");
        var parameters = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        if (element.TryGetProperty("parameters", out var paramsEl) && paramsEl.ValueKind == JsonValueKind.Object)
        {
            foreach (var prop in paramsEl.EnumerateObject())
                parameters[prop.Name] = prop.Value.GetString() ?? string.Empty;
        }

        foreach (var prop in element.EnumerateObject())
        {
            if (prop.NameEquals("type") || prop.NameEquals("parameters"))
                continue;

            if (prop.Value.ValueKind == JsonValueKind.String)
                parameters[prop.Name] = prop.Value.GetString() ?? string.Empty;
        }

        return new IngestionRuleActionSpec(type, parameters);
    }

    private static TEnum ParseEnum<TEnum>(JsonElement element, string propertyName)
        where TEnum : struct, Enum
    {
        if (!element.TryGetProperty(propertyName, out var el))
            throw new ArgumentException($"Missing property '{propertyName}'.");

        if (el.ValueKind == JsonValueKind.String)
        {
            var name = el.GetString();
            if (name is not null && Enum.TryParse<TEnum>(name, ignoreCase: true, out var parsed))
                return parsed;
        }
        else if (el.TryGetByte(out var byteVal) && Enum.IsDefined(typeof(TEnum), byteVal))
        {
            return (TEnum)(object)byteVal;
        }

        throw new ArgumentException($"Invalid {propertyName} value.");
    }
}