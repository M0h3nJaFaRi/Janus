using Framework.Localization;

namespace Janus.Framework.UnitTests.Localization;

public sealed class JanusRequestCultureTests
{
    [Theory]
    [InlineData(null, "fa")]
    [InlineData("", "fa")]
    [InlineData("fa-IR", "fa")]
    [InlineData("en-US,fa-IR;q=0.9", "en")]
    public void ResolveUiLanguage_maps_accept_header(string? header, string expected) =>
        Assert.Equal(expected, JanusRequestCulture.ResolveUiLanguage(header));
}