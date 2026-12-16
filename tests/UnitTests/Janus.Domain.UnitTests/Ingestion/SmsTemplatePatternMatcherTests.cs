using Janus.Domain.Models.Core.Services;
using Xunit;

namespace Janus.Domain.UnitTests.Ingestion;

public sealed class SmsTemplatePatternMatcherTests
{
    [Fact]
    public void TryMatch_extracts_named_amount_group()
    {
        const string pattern = @"مبلغ\s+(?<amount>[\d,]+)\s+ریال";
        var groups = new[] { "amount" };

        var ok = SmsTemplatePatternMatcher.TryMatch(
            pattern,
            groups,
            "مبلغ 1,234,567 ریال",
            out var captures);

        Assert.True(ok);
        Assert.Equal("1,234,567", captures["amount"]);
    }
}