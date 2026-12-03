using System.Diagnostics;

namespace Janus.Infrastructure.Persistence.EF.IntegrationTests.Ingestion;

/// <summary>
/// M1-T9: ING-01 commit path through real MySQL (Testcontainers).
/// Time budget is documented in <c>docs/feature/M1-spec.md</c> §8.
/// </summary>
[Collection(MySqlIntegrationTestCollection.Name)]
public sealed class M1T9ImportCommitPerformanceTests(MySqlContainerFixture fixture)
{
    public const int RowCount = 50_000;

    /// <summary>
    /// Documented M1 time budget for a full 50k commit on mysql:8.0.36 (measured baseline on agent hardware TBD in CI opt-in).
    /// </summary>
    public static readonly TimeSpan DocumentedTimeBudget = TimeSpan.FromMinutes(10);

    [RequiresImportPerfFact]
    [Trait("Category", "Performance")]
    [Trait("Area", "Ingestion")]
    [Trait("Milestone", "M1-T9")]
    public async Task M1_T9_ING01_commit_50k_rows_completes_within_10_minute_budget()
    {
        Assert.True(fixture.IsAvailable, "MySQL fixture was not initialized.");

        var csv = ImportPerfCsvBuilder.BuildExpenseImportCsv(RowCount);

        await using (var seedContext = fixture.CreateContext(null))
        {
            var seed = await ImportCommitPerfTestHarness.SeedLedgerWithAccountsAsync(seedContext, CancellationToken.None)
                .ConfigureAwait(false);

            await using var importContext = fixture.CreateContext(seed.LedgerId);
            var handler = ImportCommitPerfTestHarness.CreateCommitHandler(importContext);
            var command = ImportCommitPerfTestHarness.BuildCommitCommand(seed, csv);

            var stopwatch = Stopwatch.StartNew();
            var result = await handler.HandleAsync(command, CancellationToken.None).ConfigureAwait(false);
            stopwatch.Stop();

            Assert.Equal(RowCount, result.CommittedCount);
            Assert.Equal(0, result.SkippedDuplicateCount);
            Assert.Equal(0, result.ErrorCount);
            Assert.True(
                stopwatch.Elapsed <= DocumentedTimeBudget,
                $"50k import took {stopwatch.Elapsed.TotalSeconds:F1}s; budget is {DocumentedTimeBudget.TotalSeconds:F0}s.");

            var persisted = await ImportCommitPerfTestHarness
                .CountLedgerTransactionsAsync(fixture, seed.LedgerId, CancellationToken.None)
                .ConfigureAwait(false);
            Assert.Equal(RowCount, persisted);
        }
    }
}