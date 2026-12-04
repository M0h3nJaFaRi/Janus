using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace Common.Presentation.Api.Swagger;

/// <summary>
/// Adds RFC 7807-style problem response entries shared by Janus API controllers.
/// </summary>
internal sealed class ApiProblemResponsesOperationFilter : IOperationFilter
{
    public void Apply(OpenApiOperation operation, OperationFilterContext context)
    {
        Add(operation, "400", "Bad request (validation, missing idempotency key, malformed body).");
        Add(operation, "401", "Missing or invalid API credentials.");
        Add(operation, "403", "Caller lacks permission for the ledger or resource.");
        Add(operation, "404", "Ledger, obligation, or child resource not found.");
        Add(operation, "409", "Conflict (concurrency, illegal state transition, idempotency payload mismatch).");
        Add(operation, "422", "Business rule violation with stable error code.");
        Add(operation, "500", "Unexpected server error.");
    }

    private static void Add(OpenApiOperation operation, string statusCode, string description)
    {
        operation.Responses ??= new OpenApiResponses();
        if (operation.Responses.ContainsKey(statusCode))
            return;

        operation.Responses.Add(statusCode, new OpenApiResponse { Description = description });
    }
}