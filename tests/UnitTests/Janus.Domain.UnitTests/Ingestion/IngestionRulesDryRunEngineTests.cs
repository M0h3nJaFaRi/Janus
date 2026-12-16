using Janus.Domain.Models.Core.Aggregate.Ingestion;
using Janus.Domain.Models.Core.Aggregate.Ingestion.ValueObjects;
using Janus.Domain.Models.Core.Services;
using Xunit;

namespace Janus.Domain.UnitTests.Ingestion;

public sealed class IngestionRulesDryRunEngineTests
{
    private const string CategoryRuleJson =
        """
        {
          "schemaVersion": 1,
          "conditions": {
            "type": "and",
            "children": [
              { "type": "compare", "field": "Amount", "op": "GreaterThanOrEqual", "value": "1000" }
            ]
          },
          "actions": [
            { "type": "SetCategory", "categoryId": "01940000-0000-7000-8000-000000000901" }
          ]
        }
        """;

    [Fact]
    public void Evaluate_matches_amount_rule()
    {
        var ledgerId = Guid.CreateVersion7();
        var rule = IngestionRule.Create(
            Guid.CreateVersion7(),
            ledgerId,
            "High amount",
            isEnabled: true,
            sortOrder: 1,
            stopProcessing: false,
            CategoryRuleJson);

        var context = new IngestionRuleEvaluationContext(
            ledgerId,
            null,
            1_500m,
            new DateOnly(2026, 12, 16),
            "Coffee",
            1,
            2,
            [],
            []);

        var matches = IngestionRulesDryRunEngine.Evaluate([rule], context);

        Assert.Single(matches);
        Assert.Equal("High amount", matches[0].RuleName);
    }

    [Fact]
    public void Evaluate_honors_stop_processing()
    {
        var ledgerId = Guid.CreateVersion7();
        var first = IngestionRule.Create(
            Guid.CreateVersion7(),
            ledgerId,
            "Stopper",
            isEnabled: true,
            sortOrder: 1,
            stopProcessing: true,
            CategoryRuleJson);

        var second = IngestionRule.Create(
            Guid.CreateVersion7(),
            ledgerId,
            "Never reached",
            isEnabled: true,
            sortOrder: 2,
            stopProcessing: false,
            CategoryRuleJson);

        var context = new IngestionRuleEvaluationContext(
            ledgerId,
            null,
            2_000m,
            new DateOnly(2026, 12, 16),
            null,
            1,
            2,
            [],
            []);

        var matches = IngestionRulesDryRunEngine.Evaluate([first, second], context);

        Assert.Single(matches);
        Assert.Equal("Stopper", matches[0].RuleName);
    }
}