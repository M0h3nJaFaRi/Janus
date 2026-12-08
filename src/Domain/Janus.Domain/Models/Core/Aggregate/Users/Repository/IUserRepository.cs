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

    /// <summary>Returns true when a non-deleted user has the email.</summary>
    Task<bool> ExistsByEmailAsync(string email, CancellationToken cancellationToken = default);

    /// <summary>Returns true when a non-deleted user has the phone.</summary>
    Task<bool> ExistsByPhoneAsync(string phone, CancellationToken cancellationToken = default);
}