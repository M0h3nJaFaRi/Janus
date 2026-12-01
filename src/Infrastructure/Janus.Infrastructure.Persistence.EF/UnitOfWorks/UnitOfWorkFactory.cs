using Microsoft.Extensions.DependencyInjection;
using Common.Infrastructure.Persistence.EF.UnitOfWork;
using Janus.Infrastructure.Persistence.EF.DbContexts;
using Common.Infrastructure.Persistence.EF.Enums;

namespace Janus.Infrastructure.Persistence.EF.UnitOfWorks;
internal sealed class UnitOfWorkFactory(IServiceProvider serviceProvider) : IUnitOfWorkFactory
{
    public IUnitOfWork Create(PersistenceDatabase database = PersistenceDatabase.Janus)
    {
        return database switch
        {
            PersistenceDatabase.Janus => serviceProvider.GetRequiredService<EfUnitOfWork<JanusDbContext>>(),
            _ => throw new ArgumentOutOfRangeException(nameof(database), database, null)
        };
    }
}