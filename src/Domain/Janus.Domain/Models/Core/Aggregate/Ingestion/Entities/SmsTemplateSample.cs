using Common.Domain.Core;

namespace Janus.Domain.Models.Core.Aggregate.Ingestion.Entities;

/// <summary>Fixture SMS used to validate a template pattern (ING-02 harness).</summary>
public sealed class SmsTemplateSample : Entity<Guid>
{
    private SmsTemplateSample()
    {
        SampleMessage = null!;
        ExpectedCapturesJson = null!;
    }

    /// <summary>Parent pattern row.</summary>
    public Guid PatternId { get; private set; }

    /// <summary>Full synthetic SMS body.</summary>
    public string SampleMessage { get; private set; }

    /// <summary>JSON object: named group → expected capture (UTF-8).</summary>
    public string ExpectedCapturesJson { get; private set; }

    /// <summary>Creates a harness sample row.</summary>
    public static SmsTemplateSample Create(
        Guid id,
        Guid patternId,
        string sampleMessage,
        string expectedCapturesJson,
        ulong? createdBy = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(sampleMessage);
        ArgumentException.ThrowIfNullOrWhiteSpace(expectedCapturesJson);

        return new SmsTemplateSample(id, createdBy)
        {
            PatternId = patternId,
            SampleMessage = sampleMessage.Trim(),
            ExpectedCapturesJson = expectedCapturesJson.Trim(),
        };
    }

    private SmsTemplateSample(Guid id, ulong? createdBy) : base(id, createdBy) { }
}