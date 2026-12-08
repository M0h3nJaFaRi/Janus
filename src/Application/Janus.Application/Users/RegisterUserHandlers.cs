using Common.Application.Cqrs.Abstractions.Commands.Handler;
using Common.Domain.Exceptions.Adapters;
using Janus.Application.Contracts.Persistence;
using Janus.Application.Contracts.Users;
using Janus.Application.Contracts.Users.RegisterUser;
using Janus.Domain.Models.Core.Aggregate.Users;
using Janus.Domain.Models.Core.Aggregate.Users.Repository;

namespace Janus.Application.Users;

internal sealed class RegisterUserCommandHandler(
    IUserRepository users,
    IJanusUnitOfWork unitOfWork) : ICommandHandler<RegisterUserCommand, UserProfileDto>
{
    public async Task<UserProfileDto> HandleAsync(RegisterUserCommand request, CancellationToken cancellationToken)
    {
        var email = NormalizeOptional(request.Email);
        var phone = NormalizeOptional(request.Phone);

        if (email is not null && await users.ExistsByEmailAsync(email, cancellationToken).ConfigureAwait(false))
            throw new AlreadyExistsException("User", email);

        if (phone is not null && await users.ExistsByPhoneAsync(phone, cancellationToken).ConfigureAwait(false))
            throw new AlreadyExistsException("User", phone);

        var locale = string.IsNullOrWhiteSpace(request.PreferredLocale) ? "fa-IR" : request.PreferredLocale.Trim();
        var userId = Guid.CreateVersion7();
        var user = User.Create(userId, request.DisplayName, email, phone, locale);

        await users.AddAsync(user, cancellationToken).ConfigureAwait(false);
        await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        return new UserProfileDto(user.Id, user.DisplayName, user.PreferredLocale);
    }

    private static string? NormalizeOptional(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}