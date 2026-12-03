using FluentValidation;

namespace Janus.Application.Contracts.Client.Settings;

public sealed class UpdateUserClientSettingsCommandValidator : AbstractValidator<UpdateUserClientSettingsCommand>
{
    public UpdateUserClientSettingsCommandValidator()
    {
        RuleFor(x => x.IdempotencyId).NotEmpty();
        RuleFor(x => x.AppLockMode).IsInEnum();
    }
}