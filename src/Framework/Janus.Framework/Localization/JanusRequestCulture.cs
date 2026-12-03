namespace Framework.Localization;

/// <summary>
/// Request-scoped culture keys for PLT-10.
/// </summary>
public static class JanusRequestCulture
{
    /// <summary>HttpContext.Items key for resolved UI language (<c>fa</c> or <c>en</c>).</summary>
    public const string ItemsKey = "Janus.UiLanguage";

    /// <summary>Supported BCP-47 tags exposed by the API.</summary>
    public static readonly IReadOnlyList<string> SupportedCultures = ["fa-IR", "en-US"];

    /// <summary>Resolves <paramref name="acceptLanguageHeader"/> to <c>fa</c> or <c>en</c>.</summary>
    public static string ResolveUiLanguage(string? acceptLanguageHeader)
    {
        if (string.IsNullOrWhiteSpace(acceptLanguageHeader))
            return "fa";

        var first = acceptLanguageHeader.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)[0];
        if (first.StartsWith("en", StringComparison.OrdinalIgnoreCase))
            return "en";

        return "fa";
    }

    public static string ToBcp47(string uiLanguage) =>
        uiLanguage.Equals("en", StringComparison.OrdinalIgnoreCase) ? "en-US" : "fa-IR";
}