using Common.Application.Idempotency;
using Janus.Infrastructure.Idempotency;
using Janus.Infrastructure.Persistence.EF.DbContexts;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Janus.Api.IntegrationTests;

public sealed class JanusApiWebApplicationFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Development");

        builder.ConfigureServices(services =>
        {
            services.RemoveAll<DbContextOptions<JanusDbContext>>();
            services.RemoveAll<JanusDbContext>();

            services.AddDbContext<JanusDbContext>((sp, options) =>
                options.UseInMemoryDatabase($"janus-smoke-{Guid.NewGuid()}"));

            services.RemoveAll<IIdempotencyStore>();
            services.AddSingleton<IIdempotencyStore, MemoryIdempotencyStore>();
        });
    }
}