using Janus.Domain.Models.Core.Aggregate.Ingestion;
using Janus.Domain.Models.Core.Services;

namespace Janus.Application.Ingestion;

/// <summary>Validates every sample message in a template pack (ING-02 CI harness).</summary>
public static class SmsTemplatePackTestHarness
{
    /// <summary>Runs all bundled samples; returns false with aggregated errors in <paramref name="errors"/>.</summary>
    public static bool TryValidateAll(SmsTemplatePack pack, out IReadOnlyList<string> errors)
    {
        ArgumentNullException.ThrowIfNull(pack);

        var list = new List<string>();

        foreach (var pattern in pack.Patterns)
        {
            var groups = SmsTemplateBundledPackFactory.ParseNamedGroupsJson(pattern.NamedGroupsJson);

            foreach (var sample in pattern.Samples)
            {
                if (!SmsTemplatePatternMatcher.TryMatch(pattern.Pattern, groups, sample.SampleMessage, out var captures))
                {
                    list.Add($"Pattern {pattern.BankCode}/{pattern.MessageKind}: sample did not match.");
                    continue;
                }

                var expected = SmsTemplateBundledPackFactory.ParseExpectedCapturesJson(sample.ExpectedCapturesJson);
                foreach (var (key, expectedValue) in expected)
                {
                    if (!captures.TryGetValue(key, out var actual) || !string.Equals(actual, expectedValue, StringComparison.Ordinal))
                    {
                        list.Add(
                            $"Pattern {pattern.BankCode}/{pattern.MessageKind}: capture '{key}' expected '{expectedValue}' but got '{actual ?? "(missing)"}'.");
                    }
                }
            }
        }

        errors = list;
        return list.Count == 0;
    }
}