using Janus.Domain.Models.Core.Services;
using Xunit;

namespace Janus.Domain.UnitTests.Ledger;

public sealed class PayeeTextNormalizerTests
{
    [Theory]
    [InlineData("  Starbucks  ", "starbucks")]
    [InlineData(null, "")]
  [InlineData("", "")]
    public void Normalize_trims_and_lowers(string? input, string expected)
    {
        Assert.Equal(expected, PayeeTextNormalizer.Normalize(input));
    }
}