using Janus.Domain.Models.Core.Aggregate.Users;

namespace Janus.Domain.Models.Core.Aggregate.Users.Repository;

/// <summary>
/// Platform user persistence port.
/// </summary>
public interface IUserRepository
{
    /// <summary>Loads a user without change tracking.</summary>
    Task<User?> GetByIdAsync(Guid userId, CancellationToken cancellationToken = default);

    /// <summary>Loads a user with change tracking.</summary>
    Task<User?> GetByIdForUpdateAsync(Guid userId, CancellationToken cancellationToken = default);

    /// <summary>Stages a new user.</summary>
    Task AddAsync(User user, CancellationToken cancellationToken = default);

    /// <summary>Finds a user by normalized email (case-insensitive match on stored email).</summary>
    Task<User?> GetByEmailAsync(string normalizedEmail, CancellationToken cancellationToken = default);
}