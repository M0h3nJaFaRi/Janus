using Janus.Application.Ingestion;
using Xunit;

namespace Janus.Application.UnitTests.Ingestion;

public sealed class SmsTemplateBundledPackHarnessTests
{
    [Fact]
    public void Bundled_v1_pack_passes_all_sample_tests()
    {
        var pack = SmsTemplateBundledPackFactory.CreateV1();

        var ok = SmsTemplatePackTestHarness.TryValidateAll(pack, out var errors);

        Assert.True(ok, string.Join(Environment.NewLine, errors));
        Assert.Equal(3, pack.Patterns.Count);
    }
}