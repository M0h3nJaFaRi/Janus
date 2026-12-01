using System.Reflection;
using Microsoft.EntityFrameworkCore;
using Common.Infrastructure.Persistence.EF.DbContexts;

namespace Janus.Infrastructure.Persistence.EF.DbContexts;

/// <summary>
/// Janus accounting service MySQL DbContext.
/// </summary>
public sealed class JanusDbContext(DbContextOptions<JanusDbContext> options) : BaseDbContext(options)
{
    /// <inheritdoc />
    protected override Assembly ConfigurationsAssembly => typeof(JanusDbContext).Assembly;

    protected sealed override void OnModelCreatingInternal(ModelBuilder modelBuilder)
    {
        base.OnModelCreatingInternal(modelBuilder);
    }
}