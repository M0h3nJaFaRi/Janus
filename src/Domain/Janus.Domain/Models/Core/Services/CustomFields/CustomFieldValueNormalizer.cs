using Janus.Domain.Models.Core.Aggregate.CustomFields;
using Janus.Domain.Models.Core.Aggregate.CustomFields.Enums;

namespace Janus.Domain.Models.Core.Services.CustomFields;

/// <summary>
/// Normalizes and validates custom field payloads against a definition (LED-13).
/// </summary>
public static class CustomFieldValueNormalizer
{
    /// <summary>
    /// Result of successful normalization.
    /// </summary>
    public sealed record NormalizedValue(
        string? Text,
        decimal? Number,
        bool? Boolean,
        DateOnly? Date,
        string? OptionKey);

    /// <summary>
    /// Validates input and returns typed columns for persistence.
    /// </summary>
    public static NormalizedValue Normalize(LedgerCustomFieldDefinition definition, CustomFieldValueInput input)
    {
        ArgumentNullException.ThrowIfNull(definition);
        ArgumentNullException.ThrowIfNull(input);

        return definition.ValueType switch
        {
            CustomFieldValueType.Text => new NormalizedValue(
                RequireText(input.Text),
                null,
                null,
                null,
                null),
            CustomFieldValueType.Number => new NormalizedValue(
                null,
                RequireNumber(input.Number),
                null,
                null,
                null),
            CustomFieldValueType.Boolean => new NormalizedValue(
                null,
                null,
                RequireBoolean(input.Boolean),
                null,
                null),
            CustomFieldValueType.Date => new NormalizedValue(
                null,
                null,
                null,
                RequireDate(input.Date),
                null),
            CustomFieldValueType.SingleSelect => new NormalizedValue(
                null,
                null,
                null,
                null,
                RequireOption(definition, input.OptionKey)),
            _ => throw new ArgumentOutOfRangeException(nameof(definition), definition.ValueType, "Unsupported custom field type."),
        };
    }

    private static string RequireText(string? text)
    {
        if (string.IsNullOrWhiteSpace(text))
            throw new ArgumentException("Text value is required.", nameof(text));

        var trimmed = text.Trim();
        if (trimmed.Length > 500)
            throw new ArgumentException("Text value cannot exceed 500 characters.", nameof(text));

        return trimmed;
    }

    private static decimal RequireNumber(decimal? number)
    {
        if (number is null)
            throw new ArgumentException("Number value is required.", nameof(number));

        return number.Value;
    }

    private static bool RequireBoolean(bool? value)
    {
        if (value is null)
            throw new ArgumentException("Boolean value is required.", nameof(value));

        return value.Value;
    }

    private static DateOnly RequireDate(DateOnly? date)
    {
        if (date is null)
            throw new ArgumentException("Date value is required.", nameof(date));

        return date.Value;
    }

    private static string RequireOption(LedgerCustomFieldDefinition definition, string? optionKey)
    {
        if (string.IsNullOrWhiteSpace(optionKey))
            throw new ArgumentException("Option key is required.", nameof(optionKey));

        var key = optionKey.Trim();
        if (!definition.ContainsOption(key))
            throw new ArgumentException($"Option '{key}' is not defined for this field.", nameof(optionKey));

        return key;
    }
}

/// <summary>
/// Raw value payload from API before normalization.
/// </summary>
public sealed class CustomFieldValueInput
{
    /// <summary>Text when type is Text.</summary>
    public string? Text { get; init; }

    /// <summary>Number when type is Number.</summary>
    public decimal? Number { get; init; }

    /// <summary>Boolean when type is Boolean.</summary>
    public bool? Boolean { get; init; }

    /// <summary>Date when type is Date.</summary>
    public DateOnly? Date { get; init; }

    /// <summary>Option key when type is SingleSelect.</summary>
    public string? OptionKey { get; init; }
}