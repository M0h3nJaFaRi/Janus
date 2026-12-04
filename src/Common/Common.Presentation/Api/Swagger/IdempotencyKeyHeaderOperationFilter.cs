using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace Common.Presentation.Api.Swagger;

/// <summary>
/// Documents the required <c>Idempotency-Key</c> header on mutating HTTP operations.
/// </summary>
internal sealed class IdempotencyKeyHeaderOperationFilter : IOperationFilter
{
    private const string HeaderName = "Idempotency-Key";

    public void Apply(OpenApiOperation operation, OperationFilterContext context)
    {
        var method = context.ApiDescription.HttpMethod;
        if (method is not ("POST" or "PUT" or "PATCH" or "DELETE"))
            return;

        operation.Parameters ??= [];
        if (operation.Parameters.Any(p => string.Equals(p.Name, HeaderName, StringComparison.OrdinalIgnoreCase)))
            return;

        operation.Parameters.Add(new OpenApiParameter
        {
            Name = HeaderName,
            In = ParameterLocation.Header,
            Required = true,
            Description = "Non-empty GUID; safe replays return the original response.",
            Schema = new OpenApiSchema
            {
                Type = JsonSchemaType.String,
                Format = "uuid",
            },
        });
    }
}