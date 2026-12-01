using Janus.Infrastructure.Persistence.EF.DbContexts;
using Common.Infrastructure.Persistence.EF.DbContexts;

namespace Janus.Infrastructure.Persistence.EF.Configuration;

/// <summary>
/// Maps each Janus EF context to its <see cref="Configuration.Options.DatabaseOptions"/> key.
/// </summary>
public static class JanusDbContextRegistration
{
    public static readonly IReadOnlyList<DbContextRegistration> All =
    [
        new(typeof(JanusDbContext), "Janus"),
    ];

    public sealed record DbContextRegistration(Type ContextType, string ConfigurationKey);
}