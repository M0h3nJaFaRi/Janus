using Common.Presentation.Api.Response;
using Microsoft.AspNetCore.Http;

namespace Common.Presentation.Api.Localization;

/// <summary>
/// Optionally localizes RFC 7807 problem payloads for the request culture (PLT-10).
/// </summary>
public interface IApiProblemLocalizer
{
    /// <summary>Applies culture-specific titles and details when known.</summary>
    ApiProblemDetails Localize(HttpContext context, ApiProblemDetails problem);
}