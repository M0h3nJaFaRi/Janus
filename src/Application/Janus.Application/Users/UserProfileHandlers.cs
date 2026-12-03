using Common.Application.Authorization.Abstraction;
using Common.Application.Authorization.Contracts;
using Common.Application.Cqrs.Abstractions.Commands.Handler;
using Common.Application.Cqrs.Abstractions.Queries.Handler;
using Common.Domain.Exceptions.Adapters;
using Janus.Application.Contracts.Persistence;
using Janus.Application.Contracts.Users;
using Janus.Application.Contracts.Users.GetCurrentUserProfile;
using Janus.Application.Contracts.Users.UpdateUserLocale;
using Janus.Application.Ledgers;
using Janus.Domain.Models.Core.Aggregate.Users.Repository;

namespace Janus.Application.Users;

internal sealed class GetCurrentUserProfileAuthorizationPolicy(ICurrentUserAccessor currentUser)
    : IAuthorizationPolicy<GetCurrentUserProfileQuery>
{
    public Task<AuthorizationResult> AuthorizeAsync(GetCurrentUserProfileQuery request, CancellationToken cancellationToken) =>
        LedgerMembership.RequireAuthenticatedAsync(currentUser, cancellationToken);
}

internal sealed class GetCurrentUserProfileQueryHandler(
    ICurrentUserAccessor currentUser,
    IUserRepository users) : IQueryHandler<GetCurrentUserProfileQuery, UserProfileDto>
{
    public async Task<UserProfileDto> HandleAsync(GetCurrentUserProfileQuery request, CancellationToken cancellationToken)
    {
        var userId = currentUser.UserId!.Value;
        var user = await users.GetByIdAsync(userId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("User", userId);

        return new UserProfileDto(user.Id, user.DisplayName, user.PreferredLocale);
    }
}

internal sealed class UpdateUserLocaleAuthorizationPolicy(ICurrentUserAccessor currentUser)
    : IAuthorizationPolicy<UpdateUserLocaleCommand>
{
    public Task<AuthorizationResult> AuthorizeAsync(UpdateUserLocaleCommand request, CancellationToken cancellationToken) =>
        LedgerMembership.RequireAuthenticatedAsync(currentUser, cancellationToken);
}

internal sealed class UpdateUserLocaleCommandHandler(
    ICurrentUserAccessor currentUser,
    IUserRepository users,
    IJanusUnitOfWork unitOfWork) : ICommandHandler<UpdateUserLocaleCommand, UserProfileDto>
{
    public async Task<UserProfileDto> HandleAsync(UpdateUserLocaleCommand request, CancellationToken cancellationToken)
    {
        var userId = currentUser.UserId!.Value;
        var user = await users.GetByIdForUpdateAsync(userId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("User", userId);

        user.UpdateProfile(user.DisplayName, user.Email, user.Phone, request.PreferredLocale);
        await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        return new UserProfileDto(user.Id, user.DisplayName, user.PreferredLocale);
    }
}