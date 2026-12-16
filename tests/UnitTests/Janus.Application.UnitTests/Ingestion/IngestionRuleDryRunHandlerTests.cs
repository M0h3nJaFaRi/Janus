using Janus.Application.Contracts.Ingestion.Rules;
using Janus.Application.Ingestion;
using Janus.Domain.Models.Core.Aggregate.Ingestion;
using Janus.Domain.Models.Core.Aggregate.Ingestion.Repository;
using Xunit;

namespace Janus.Application.UnitTests.Ingestion;

public sealed class IngestionRuleDryRunHandlerTests
{
    private const string RuleJson =
        """
        {
          "schemaVersion": 1,
          "conditions": {
            "type": "compare",
            "field": "PayeeText",
            "op": "Contains",
            "value": "market"
          },
          "actions": [
            { "type": "AddTag", "tagId": "01940000-0000-7000-8000-000000000902" }
          ]
        }
        """;

    [Fact]
    public async Task Dry_run_returns_matches_and_execution_repository_stays_unused()
    {
        var ledgerId = Guid.CreateVersion7();
        var repo = new FakeIngestionRuleRepository();
        var executionRepo = new FakeIngestionRuleExecutionRepository();

        await repo.AddAsync(
            IngestionRule.Create(
                Guid.CreateVersion7(),
                ledgerId,
                "Market tag",
                true,
                1,
                false,
                RuleJson),
            CancellationToken.None);

        var handler = new DryRunIngestionRulesQueryHandler(repo);
        var result = await handler.HandleAsync(
            new DryRunIngestionRulesQuery(
                ledgerId,
                null,
                100m,
                new DateOnly(2026, 12, 16),
                "City market purchase",
                10,
                20,
                [],
                []),
            CancellationToken.None);

        Assert.True(result.DryRun);
        Assert.Single(result.Matches);
        Assert.Equal(0, executionRepo.AddCount);
    }

    private sealed class FakeIngestionRuleRepository : IIngestionRuleRepository
    {
        private readonly List<IngestionRule> _rules = [];

        public Task AddAsync(IngestionRule rule, CancellationToken cancellationToken = default)
        {
            _rules.Add(rule);
            return Task.CompletedTask;
        }

        public Task<IngestionRule?> GetByIdAsync(Guid ledgerId, Guid ruleId, CancellationToken cancellationToken = default) =>
            Task.FromResult(_rules.FirstOrDefault(r => r.LedgerId == ledgerId && r.Id == ruleId));

        public Task<IngestionRule?> GetByIdForUpdateAsync(Guid ledgerId, Guid ruleId, CancellationToken cancellationToken = default) =>
            GetByIdAsync(ledgerId, ruleId, cancellationToken);

        public Task<IReadOnlyList<IngestionRule>> ListForLedgerAsync(Guid ledgerId, CancellationToken cancellationToken = default) =>
            Task.FromResult<IReadOnlyList<IngestionRule>>(_rules.Where(r => r.LedgerId == ledgerId).ToList());
    }

    private sealed class FakeIngestionRuleExecutionRepository : IIngestionRuleExecutionRepository
    {
        public int AddCount { get; private set; }

        public Task AddAsync(IngestionRuleExecution execution, CancellationToken cancellationToken = default)
        {
            AddCount++;
            return Task.CompletedTask;
        }
    }
}