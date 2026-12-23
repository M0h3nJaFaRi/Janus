using Janus.Domain.Models.Core.Aggregate.Users;
using Janus.Domain.Models.Core.Aggregate.Users.Repository;
using Janus.Infrastructure.Persistence.EF.DbContexts;
using Microsoft.EntityFrameworkCore;

namespace Janus.Infrastructure.Persistence.EF.DbContexts.Repositories;

internal sealed class UserRepository(JanusDbContext dbContext) : IUserRepository
{
    public Task<User?> GetByIdAsync(Guid userId, CancellationToken cancellationToken = default) =>
        dbContext.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == userId, cancellationToken);

    public Task<User?> GetByIdForUpdateAsync(Guid userId, CancellationToken cancellationToken = default) =>
        dbContext.Users.FirstOrDefaultAsync(u => u.Id == userId, cancellationToken);

    public async Task AddAsync(User user, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(user);
        await dbContext.Users.AddAsync(user, cancellationToken).ConfigureAwait(false);
    }

    public Task<User?> GetByEmailAsync(string normalizedEmail, CancellationToken cancellationToken = default) =>
        dbContext.Users.AsNoTracking()
            .FirstOrDefaultAsync(u => u.Email != null && u.Email == normalizedEmail, cancellationToken);
}