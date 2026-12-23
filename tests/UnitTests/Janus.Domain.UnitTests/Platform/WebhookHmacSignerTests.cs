using Janus.Domain.Models.Core.Services;
using Xunit;

namespace Janus.Domain.UnitTests.Platform;

public sealed class WebhookHmacSignerTests
{
    [Fact]
    public void Sign_is_deterministic_for_same_inputs()
    {
        const string secret = "test-secret";
        const string payload = """{"a":1}""";
        const long ts = 1_700_000_000;

        var a = WebhookHmacSigner.Sign(secret, ts, payload);
        var b = WebhookHmacSigner.Sign(secret, ts, payload);

        Assert.Equal(a, b);
        Assert.Equal(64, a.Length);
    }
}