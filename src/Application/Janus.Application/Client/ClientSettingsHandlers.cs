using Common.Application.Authorization.Abstraction;
using Common.Application.Authorization.Contracts;
using Common.Application.Cqrs.Abstractions.Commands.Handler;
using Common.Application.Cqrs.Abstractions.Queries.Handler;
using Common.Domain.Exceptions.Adapters;
using Janus.Application.Contracts.Client.Enums;
using Janus.Application.Contracts.Client.Settings;
using Janus.Application.Contracts.Persistence;
using Janus.Application.Ledgers;
using Janus.Domain.Models.Core.Aggregate.Users.Enums;
using Janus.Domain.Models.Core.Aggregate.Users.Repository;

namespace Janus.Application.Client;

internal sealed class GetUserClientSettingsAuthorizationPolicy(ICurrentUserAccessor currentUser)
    : IAuthorizationPolicy<GetUserClientSettingsQuery>
{
    public Task<AuthorizationResult> AuthorizeAsync(GetUserClientSettingsQuery request, CancellationToken cancellationToken) =>
        LedgerMembership.RequireAuthenticatedAsync(currentUser, cancellationToken);
}

internal sealed class GetUserClientSettingsQueryHandler(
    ICurrentUserAccessor currentUser,
    IUserRepository users) : IQueryHandler<GetUserClientSettingsQuery, UserClientSettingsDto>
{
    public async Task<UserClientSettingsDto> HandleAsync(GetUserClientSettingsQuery request, CancellationToken cancellationToken)
    {
        var userId = currentUser.UserId!.Value;
        var user = await users.GetByIdAsync(userId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("User", userId);

        return user.ToClientSettingsDto();
    }
}

internal sealed class UpdateUserClientSettingsAuthorizationPolicy(ICurrentUserAccessor currentUser)
    : IAuthorizationPolicy<UpdateUserClientSettingsCommand>
{
    public Task<AuthorizationResult> AuthorizeAsync(UpdateUserClientSettingsCommand request, CancellationToken cancellationToken) =>
        LedgerMembership.RequireAuthenticatedAsync(currentUser, cancellationToken);
}

internal sealed class UpdateUserClientSettingsCommandHandler(
    ICurrentUserAccessor currentUser,
    IUserRepository users,
    IJanusUnitOfWork unitOfWork) : ICommandHandler<UpdateUserClientSettingsCommand, UserClientSettingsDto>
{
    public async Task<UserClientSettingsDto> HandleAsync(UpdateUserClientSettingsCommand request, CancellationToken cancellationToken)
    {
        var userId = currentUser.UserId!.Value;
        var user = await users.GetByIdForUpdateAsync(userId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("User", userId);

        user.UpdateClientSettings((AppLockMode)request.AppLockMode, request.HideAmountsEnabled);
        await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        return user.ToClientSettingsDto();
    }
}

internal static class ClientSettingsMapping
{
    public static UserClientSettingsDto ToClientSettingsDto(this Domain.Models.Core.Aggregate.Users.User user) =>
        new(user.Id, (AppLockModeApi)user.AppLockMode, user.HideAmountsEnabled, user.PreferredLocale);
}