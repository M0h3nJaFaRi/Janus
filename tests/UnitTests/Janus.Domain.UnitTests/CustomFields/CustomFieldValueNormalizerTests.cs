using Janus.Domain.Models.Core.Aggregate.CustomFields;
using Janus.Domain.Models.Core.Aggregate.CustomFields.Enums;
using Janus.Domain.Models.Core.Services.CustomFields;
using Xunit;

namespace Janus.Domain.UnitTests.CustomFields;

public sealed class CustomFieldValueNormalizerTests
{
    [Fact]
    public void Normalize_single_select_requires_valid_option()
    {
        var definition = LedgerCustomFieldDefinition.Create(
            Guid.NewGuid(),
            Guid.NewGuid(),
            "Branch",
            CustomFieldValueType.SingleSelect,
            CustomFieldAppliesTo.LedgerTransaction,
            ["HQ", "Remote"]);

        var normalized = CustomFieldValueNormalizer.Normalize(
            definition,
            new CustomFieldValueInput { OptionKey = "HQ" });

        Assert.Equal("HQ", normalized.OptionKey);
    }

    [Fact]
    public void Normalize_single_select_rejects_unknown_option()
    {
        var definition = LedgerCustomFieldDefinition.Create(
            Guid.NewGuid(),
            Guid.NewGuid(),
            "Branch",
            CustomFieldValueType.SingleSelect,
            CustomFieldAppliesTo.LedgerTransaction,
            ["HQ"]);

        Assert.Throws<ArgumentException>(() =>
            CustomFieldValueNormalizer.Normalize(
                definition,
                new CustomFieldValueInput { OptionKey = "DROP TABLE" }));
    }

    [Fact]
    public void Normalize_number_requires_value()
    {
        var definition = LedgerCustomFieldDefinition.Create(
            Guid.NewGuid(),
            Guid.NewGuid(),
            "Quantity",
            CustomFieldValueType.Number,
            CustomFieldAppliesTo.LedgerTransaction,
            []);

        var normalized = CustomFieldValueNormalizer.Normalize(
            definition,
            new CustomFieldValueInput { Number = 42.5m });

        Assert.Equal(42.5m, normalized.Number);
    }
}