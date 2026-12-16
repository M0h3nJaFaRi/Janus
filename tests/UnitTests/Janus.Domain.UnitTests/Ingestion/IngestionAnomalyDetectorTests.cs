using Janus.Domain.Models.Core.Services;
using Xunit;

namespace Janus.Domain.UnitTests.Ingestion;

public sealed class IngestionAnomalyDetectorTests
{
    [Fact]
    public void FindDuplicates_within_window()
    {
        var a = Guid.CreateVersion7();
        var b = Guid.CreateVersion7();
        var observations = new[]
        {
            new IngestionAnomalyDetector.AmountObservation(a, null, 500m, new DateOnly(2026, 1, 1)),
            new IngestionAnomalyDetector.AmountObservation(b, null, 500m, new DateOnly(2026, 1, 2)),
        };

        var dupes = IngestionAnomalyDetector.FindDuplicates(observations, windowDays: 3);
        Assert.Single(dupes);
    }
}