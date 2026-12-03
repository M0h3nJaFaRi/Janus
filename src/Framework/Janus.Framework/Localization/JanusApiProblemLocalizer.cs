using Common.Presentation.Api.Localization;
using Common.Presentation.Api.Response;
using Microsoft.AspNetCore.Http;

namespace Framework.Localization;

/// <summary>
/// Localizes stable machine-readable error <c>code</c> values into fa/en titles and details.
/// </summary>
public sealed class JanusApiProblemLocalizer : IApiProblemLocalizer
{
    private static readonly Dictionary<string, (string FaTitle, string FaDetail, string EnTitle, string EnDetail)> Catalog =
        new(StringComparer.Ordinal)
        {
            ["NotFound"] = ("یافت نشد", "منبع درخواستی وجود ندارد.", "Not found", "The requested resource does not exist."),
            ["InvariantViolation"] = ("نقض قاعده", "درخواست با قواعد دفتر سازگار نیست.", "Invariant violation", "The request violates ledger rules."),
            ["Unauthorized"] = ("عدم احراز هویت", "ابتدا وارد شوید.", "Unauthorized", "Authentication is required."),
            ["Forbidden"] = ("عدم دسترسی", "شما مجاز به این عملیات نیستید.", "Forbidden", "You are not allowed to perform this action."),
            ["StaleVersion"] = ("تعارض نسخه", "داده توسط دیگری تغییر کرده است.", "Version conflict", "The resource was modified by another request."),
        };

    public ApiProblemDetails Localize(HttpContext context, ApiProblemDetails problem)
    {
        if (problem.Extensions.TryGetValue("code", out var codeObj) &&
            codeObj is string code &&
            Catalog.TryGetValue(code, out var text))
        {
            var lang = context.Items.TryGetValue(JanusRequestCulture.ItemsKey, out var raw) && raw is string s
                ? s
                : "fa";

            var useEn = lang.Equals("en", StringComparison.OrdinalIgnoreCase);
            var title = useEn ? text.EnTitle : text.FaTitle;
            var detail = string.IsNullOrWhiteSpace(problem.Detail) || problem.Detail == code
                ? (useEn ? text.EnDetail : text.FaDetail)
                : problem.Detail;

            return new ApiProblemDetails
            {
                Type = problem.Type,
                Title = title,
                Status = problem.Status,
                Detail = detail,
                Instance = problem.Instance,
                Extensions = problem.Extensions,
            };
        }

        return problem;
    }
}