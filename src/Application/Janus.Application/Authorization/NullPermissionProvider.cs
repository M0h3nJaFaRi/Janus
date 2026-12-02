using Common.Application.Authorization.Abstraction;

namespace Janus.Application.Authorization;

/// <summary>
/// M0 stub: ledger authorization uses <see cref="IAuthorizationPolicy{T}"/>; attribute permissions are unused.
/// </summary>
internal sealed class NullPermissionProvider : IPermissionProvider
{
    public Task<IReadOnlySet<string>> GetEffectivePermissionsAsync(Guid userId, CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlySet<string>>(new HashSet<string>(StringComparer.Ordinal));
}