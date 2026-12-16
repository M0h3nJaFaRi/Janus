namespace Janus.Domain.Models.Core.Services;

/// <summary>Non-destructive payee key for alias lookup (LED-14).</summary>
public static class PayeeTextNormalizer
{
    public static string Normalize(string? text)
    {
        if (string.IsNullOrWhiteSpace(text))
            return string.Empty;

        return text.Trim().ToLowerInvariant();
    }
}