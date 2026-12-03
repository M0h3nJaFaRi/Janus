using System.Globalization;
using Microsoft.AspNetCore.Http;

namespace Framework.Localization;

/// <summary>
/// Parses <c>Accept-Language</c> (fa/en) and sets the request UI culture (PLT-10).
/// </summary>
public sealed class AcceptLanguageMiddleware : IMiddleware
{
    public async Task InvokeAsync(HttpContext context, RequestDelegate next)
    {
        var language = JanusRequestCulture.ResolveUiLanguage(context.Request.Headers.AcceptLanguage.ToString());
        context.Items[JanusRequestCulture.ItemsKey] = language;

        var culture = new CultureInfo(JanusRequestCulture.ToBcp47(language));
        CultureInfo.CurrentCulture = culture;
        CultureInfo.CurrentUICulture = culture;

        await next(context).ConfigureAwait(false);
    }
}