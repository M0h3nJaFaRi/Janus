namespace Janus.Infrastructure.Persistence.EF.IntegrationTests.Ingestion;

/// <summary>
/// Skips unless Docker is available; on GitHub Actions runs only when <c>JANUS_RUN_IMPORT_PERF=1</c> (see M1-spec §8).
/// </summary>
[AttributeUsage(AttributeTargets.Method)]
internal sealed class RequiresImportPerfFactAttribute : FactAttribute
{
    public const string CiSkipReason =
        "M1-T9 50k-row import perf test is opt-in on CI (multi-minute MySQL workload). Set JANUS_RUN_IMPORT_PERF=1. See docs/feature/M1-spec.md §8.";

    public RequiresImportPerfFactAttribute()
    {
        if (!DockerProbe.IsAvailable)
        {
            Skip = "Docker is not running (required for Testcontainers MySQL integration tests).";
            return;
        }

        var runHeavy = string.Equals(
            Environment.GetEnvironmentVariable("JANUS_RUN_IMPORT_PERF"),
            "1",
            StringComparison.Ordinal);

        var onCi = string.Equals(
            Environment.GetEnvironmentVariable("GITHUB_ACTIONS"),
            "true",
            StringComparison.OrdinalIgnoreCase);

        if (onCi && !runHeavy)
            Skip = CiSkipReason;
    }
}