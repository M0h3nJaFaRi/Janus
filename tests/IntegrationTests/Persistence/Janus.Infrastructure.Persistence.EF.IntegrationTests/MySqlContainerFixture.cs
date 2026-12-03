using Janus.Application.Contracts.Persistence;
using Janus.Infrastructure.Persistence.EF.DbContexts;
using Janus.Infrastructure.Persistence.EF.Interceptors;
using Janus.Infrastructure.Persistence.EF.Tenancy;
using Microsoft.EntityFrameworkCore;
using Testcontainers.MySql;

namespace Janus.Infrastructure.Persistence.EF.IntegrationTests;

public sealed class MySqlContainerFixture : IAsyncLifetime
{
    private MySqlContainer? _container;

    public string ConnectionString { get; private set; } = string.Empty;

    public bool IsAvailable { get; private set; }

    public MySqlServerVersion ServerVersion { get; } = new(new Version(8, 0, 36));

    public async Task InitializeAsync()
    {
        if (!DockerProbe.IsAvailable)
        {
            IsAvailable = false;
            return;
        }

        IsAvailable = true;

        _container = new MySqlBuilder()
            .WithImage("mysql:8.0.36")
            .WithDatabase("janus_it")
            .WithUsername("root")
            .WithPassword("testpass")
            .Build();

        await _container.StartAsync();
        ConnectionString = _container.GetConnectionString();

        await using var context = CreateContext(null);
        await context.Database.MigrateAsync();
    }

    public async Task DisposeAsync()
    {
        if (_container is not null)
        {
            await _container.DisposeAsync();
        }
    }

    public JanusDbContext CreateContext(Guid? ledgerId)
    {
        ILedgerTenantContext tenant = ledgerId is null
            ? new NullLedgerTenantContext()
            : new FixedLedgerTenantContext(ledgerId.Value);

        var options = new DbContextOptionsBuilder<JanusDbContext>()
            .UseMySql(ConnectionString, ServerVersion, builder =>
                builder.MigrationsAssembly(typeof(JanusDbContext).Assembly.GetName().Name))
            .AddInterceptors(new SoftDeleteSaveChangesInterceptor())
            .Options;

        return new JanusDbContext(options, tenant);
    }

    private sealed class FixedLedgerTenantContext(Guid ledgerId) : ILedgerTenantContext
    {
        public Guid? LedgerId { get; } = ledgerId;
    }
}

[CollectionDefinition(MySqlIntegrationTestCollection.Name)]
public sealed class MySqlIntegrationTestCollection : ICollectionFixture<MySqlContainerFixture>
{
    public const string Name = "Janus.Persistence.MySql";
}