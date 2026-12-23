using Common.Application;
using Common.Framework.HealthChecks;
using Common.Presentation;
using Common.Presentation.Api.Middlewares.ApiKeyHandling;
using Common.Presentation.Api.Middlewares.CorrelationHandling;
using Common.Presentation.Api.Middlewares.ExceptionHandling;
using Common.Presentation.Api.Middlewares.GlobalObservabilityHandling;
using Common.Presentation.Api.Middlewares.MaintenanceHandling;
using Common.Presentation.Api.Middlewares.RequestLoggingHandling;
using Common.Presentation.Api.Configuration.Options;
using Common.Framework.Contract;
using Janus.Infrastructure.Acl.DevUser;
using Janus.Infrastructure.Acl.Tenancy;
using Microsoft.Extensions.Options;
using Janus.Application;
using Janus.Domain;
using Janus.Infrastructure;
using Janus.Infrastructure.Acl;
using Janus.Infrastructure.Persistence.EF;
using Framework;
using Framework.HealthChecks;
using Framework.Localization;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.HttpLogging;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Prometheus;
using System.Reflection;

namespace Janus.Root;
public static class DependencyInjection
{
    public static IServiceCollection AddApiDependency(this IServiceCollection services, IConfiguration configuration, Assembly assembly)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);

        services.AddServiceIdentity(configuration, assembly, "Janus", "Api")
                .AddFramework(configuration, typeof(Application.AssemblyMarker).Assembly, typeof(Application.Contracts.AssemblyMarker).Assembly)
                .AddApplication(configuration)
                .AddInfrastructure(configuration)
                .AddInfrastructureEf(configuration)
                .AddAcl(configuration)
                .AddDomain(configuration)
                .AddCommonApi(configuration)
                .AddCors()
                .AddOptions()
                .AddHttpContextAccessor()
                .AddProblemDetails()
                .AddHttpLogging(options =>
                {
                    options.LoggingFields = HttpLoggingFields.RequestMethod | HttpLoggingFields.RequestPath | HttpLoggingFields.ResponseStatusCode | HttpLoggingFields.Duration;
                })
                .AddControllers();

        services.AddServiceHealth(configuration)
                .RegisterEfDatabaseCheck(configuration)
                .RegisterRedisHealthCheck(configuration);

        return services;
    }
    public static IServiceCollection AddConsumerDependency(this IServiceCollection services, IConfiguration configuration, Assembly assembly)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);

        services.AddServiceIdentity(configuration, assembly, "Janus", "Consumer")
                .AddFramework(configuration, typeof(Application.AssemblyMarker).Assembly, typeof(Application.Contracts.AssemblyMarker).Assembly)
                .AddApplication(configuration)
                .AddInfrastructure(configuration)
                .AddDomain(configuration);

        services.AddServiceHealth(configuration)
                .RegisterEfDatabaseCheck(configuration)
                .RegisterRedisHealthCheck(configuration);

        return services;
    }
    public static IServiceCollection AddSchedulerDependency(this IServiceCollection services, IConfiguration configuration, Assembly assembly)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);

        services.AddServiceIdentity(configuration, assembly, "Janus", "Scheduler")
                .AddFramework(configuration, typeof(Application.AssemblyMarker).Assembly, typeof(Application.Contracts.AssemblyMarker).Assembly)
                .AddApplication(configuration)
                .AddInfrastructure(configuration)
                .AddInfrastructureEf(configuration)
                .AddAcl(configuration)
                .AddDomain(configuration);

        services.AddServiceHealth(configuration)
                .RegisterEfDatabaseCheck(configuration)
                .RegisterRedisHealthCheck(configuration);

        return services;
    }
    public static IServiceCollection AddWorkerDependency(this IServiceCollection services, IConfiguration configuration, Assembly assembly)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);

        services.AddServiceIdentity(configuration, assembly, "Janus", "Worker")
                .AddFramework(configuration, typeof(Application.AssemblyMarker).Assembly, typeof(Application.Contracts.AssemblyMarker).Assembly)
                .AddApplication(configuration)
                .AddInfrastructure(configuration)
                .AddDomain(configuration);

        services.AddServiceHealth(configuration)
                .RegisterEfDatabaseCheck(configuration)
                .RegisterRedisHealthCheck(configuration);

        return services;
    }

    public static IServiceProvider ValidateAssembly(this IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        AuthorizationPolicyValidator.ValidateAuthorizationPolicy(scope.ServiceProvider, typeof(Application.Contracts.AssemblyMarker).Assembly);

        return serviceProvider;
    }

    public static WebApplication UseApiPipeline(this WebApplication app)
    {
        var identity = app.Services.GetRequiredService<ServiceIdentity>();
          
            // 1. Must be first so every later middleware sees the stripped path
        app.UsePathBase($"/{identity.Namespace.ToLowerInvariant().Trim('/')}/{identity.Component.ToLowerInvariant().Trim('/')}")
           
           // 2. every later log/problem response gets the id
           .UseMiddleware<CorrelationIdMiddleware>()
           
           // 2b. PLT-10 Accept-Language before handlers and problem localization
           .UseMiddleware<AcceptLanguageMiddleware>()
           
           // 3. outside ExceptionHandling: sees final status + exception
           .UseMiddleware<GlobalObservabilityMiddleware>()
           
           // 4. outside ExceptionHandling: logs the final status
           .UseMiddleware<RequestLoggingMiddleware>()
           
           // 5. catches everything below, including routing errors
           .UseMiddleware<GlobalExceptionHandlingMiddleware>()
           
           // 6. explicit, so routing runs INSIDE the exception handler
           .UseRouting()
           
           // 7. after routing; preflight answered before 503/401
           .UseCors()
           
           // 8. cheap 503 before auth/timeouts/handlers
           .UseMiddleware<MaintenanceModeMiddleware>()
           
           // 9. optional: throttle before ApiKey to slow brute force
           // .UseRateLimiter();
           
           // 10. needs routing (endpoint metadata)
           .UseRequestTimeouts()
           
           // 11. API key gate
           .UseMiddleware<ApiKeyMiddleware>()
           
           // 12. development user header (when enabled)
           .UseMiddleware<DevUserMiddleware>()
           
           // 13. after routing, before authorization
           .UseAuthentication()
           
           // 14. reads endpoint metadata ([Authorize]/[AllowAnonymous])
           .UseAuthorization()
           
           // 15. ledger route tenant for EF filters
           .UseMiddleware<LedgerTenantMiddleware>();

        app.UseApiSwagger();

        return app;
    }
    public static WebApplication UseApiPipeline2(this WebApplication app)
    {
        var identity = app.Services.GetRequiredService<ServiceIdentity>();

        app.UsePathBase($"/{identity.Namespace.ToLowerInvariant().Trim('/')}/{identity.Component.ToLowerInvariant().Trim('/')}");

        app.UseMiddleware<CorrelationIdMiddleware>();
        app.UseMiddleware<GlobalObservabilityMiddleware>();
        app.UseMiddleware<RequestLoggingMiddleware>();
        app.UseMiddleware<GlobalExceptionHandlingMiddleware>();

        app.UseRouting();
        app.UseCors();

        app.UseMiddleware<MaintenanceModeMiddleware>();

        app.UseRequestTimeouts();
        app.UseMiddleware<ApiKeyMiddleware>();

        app.UseAuthentication();
        app.UseAuthorization();

        return app;
    }
    public static WebApplication MapApiEndpoints(this WebApplication app)
    {
        app.MapMetrics();
        app.MapControllers();
        app.MapServiceHealth();
        app.MapM0PlatformAliases();

        return app;
    }

    private static WebApplication UseApiSwagger(this WebApplication app)
    {
        var swagger = app.Configuration.GetSection(SwaggerOptions.SectionName).Get<SwaggerOptions>();
        if (swagger is not { Enabled: true })
            return app;

        app.UseSwagger();
        app.UseSwaggerUI(options =>
        {
            options.SwaggerEndpoint($"/swagger/{swagger.DocumentName}/swagger.json", swagger.DocumentName);
            options.RoutePrefix = swagger.RoutePrefix.Trim('/');
        });

        return app;
    }

    private static WebApplication MapM0PlatformAliases(this WebApplication app)
    {
        var identity = app.Services.GetRequiredService<ServiceIdentity>();

        app.MapGet("/health", () => TypedResults.Ok(new { status = "Healthy", tag = HealthTags.Live }))
           .AllowAnonymous()
           .ExcludeFromDescription();

        app.MapGet("/version", () => TypedResults.Ok(new
        {
            service = identity.Name,
            component = identity.Component,
            version = identity.Version,
        })).AllowAnonymous();

        return app;
    }
}