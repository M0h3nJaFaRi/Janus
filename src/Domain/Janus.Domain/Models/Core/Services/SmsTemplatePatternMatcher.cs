using System.Text.RegularExpressions;

namespace Janus.Domain.Models.Core.Services;

/// <summary>Named-group regex matching for bank SMS templates (ING-02). Parsing runs on clients; harness uses this on server.</summary>
public static class SmsTemplatePatternMatcher
{
    /// <summary>Attempts to match <paramref name="message"/> and returns captures for <paramref name="requiredGroupNames"/>.</summary>
    public static bool TryMatch(
        string pattern,
        IReadOnlyList<string> requiredGroupNames,
        string message,
        out IReadOnlyDictionary<string, string> captures)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(pattern);
        ArgumentNullException.ThrowIfNull(requiredGroupNames);
        ArgumentException.ThrowIfNullOrWhiteSpace(message);

        captures = new Dictionary<string, string>(StringComparer.Ordinal);

        var regex = CreateRegex(pattern);
        var match = regex.Match(message);
        if (!match.Success)
            return false;

        var map = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var name in requiredGroupNames)
        {
            if (string.IsNullOrWhiteSpace(name))
                continue;

            var group = match.Groups[name];
            if (!group.Success)
                return false;

            map[name.Trim()] = group.Value;
        }

        captures = map;
        return true;
    }

    private static Regex CreateRegex(string pattern) =>
        new(pattern, RegexOptions.CultureInvariant | RegexOptions.Singleline | RegexOptions.Compiled, TimeSpan.FromSeconds(2));
}