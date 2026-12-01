using Janus.Application.Contracts.Persistence;
using Janus.Infrastructure.Persistence.EF.Tenancy;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Janus.Infrastructure.Persistence.EF.DbContexts;

/// <summary>
/// Design-time factory for EF Core migrations (ADR 0004).
/// </summary>
public sealed class JanusDbContextFactory : IDesignTimeDbContextFactory<JanusDbContext>
{
    private static readonly ServerVersion ServerVersion = new MySqlServerVersion(new Version(8, 0, 36));

    public JanusDbContext CreateDbContext(string[] args)
    {
        var connectionString = Environment.GetEnvironmentVariable("JANUS_MIGRATION_CONNECTION")
            ?? "Server=127.0.0.1;Port=3306;Database=janus_dev;User=root;Password=root;";

        var optionsBuilder = new DbContextOptionsBuilder<JanusDbContext>();
        optionsBuilder.UseMySql(connectionString, ServerVersion, builder =>
            builder.MigrationsAssembly(typeof(JanusDbContext).Assembly.GetName().Name));

        ILedgerTenantContext tenant = new NullLedgerTenantContext();
        return new JanusDbContext(optionsBuilder.Options, tenant);
    }
}