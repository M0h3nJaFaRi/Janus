using Common.Infrastructure.Persistence.EF.UnitOfWork;
using Janus.Application.Contracts.Persistence;
using Janus.Infrastructure.Persistence.EF.DbContexts;

namespace Janus.Infrastructure.Persistence.EF.UnitOfWorks;

internal sealed class JanusUnitOfWork(EfUnitOfWork<JanusDbContext> inner) : IJanusUnitOfWork
{
    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) =>
        inner.SaveChangesAsync(cancellationToken);
}