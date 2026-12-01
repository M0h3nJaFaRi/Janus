using Janus.Infrastructure.Persistence.EF.DbContexts;
using Microsoft.EntityFrameworkCore;

namespace Janus.Infrastructure.UnitTests.Persistence;

public sealed class JanusDbContextFactoryTests
{
    [Fact]
    public void Design_time_factory_builds_model()
    {
        var factory = new JanusDbContextFactory();
        using var context = factory.CreateDbContext([]);

        var model = context.Model;
        Assert.NotNull(model);
    }
}