using Janus.Domain.Models.Core.Services;

namespace Janus.Domain.UnitTests.Ingestion;

public sealed class ImportTextNormalizationTests
{
    [Theory]
    [InlineData("۱٬۲۳۰٬۰۰۰", false, 1230000)]
  [InlineData("123", true, 1230)]
    public void TryParseAmount_persian_and_toman(string raw, bool toman, decimal expected)
    {
        Assert.True(ImportTextNormalization.TryParseAmount(raw, toman, out var amount));
        Assert.Equal(expected, amount);
    }
}