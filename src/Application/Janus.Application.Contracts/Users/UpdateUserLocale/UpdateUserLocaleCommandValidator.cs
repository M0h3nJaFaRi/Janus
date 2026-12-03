using FluentValidation;

namespace Janus.Application.Contracts.Users.UpdateUserLocale;

public sealed class UpdateUserLocaleCommandValidator : AbstractValidator<UpdateUserLocaleCommand>
{
    private static readonly string[] Allowed = ["fa-IR", "en-US"];

    public UpdateUserLocaleCommandValidator()
    {
        RuleFor(x => x.IdempotencyId).NotEmpty();
        RuleFor(x => x.PreferredLocale)
            .Must(v => Allowed.Contains(v, StringComparer.Ordinal))
            .WithMessage("Preferred locale must be fa-IR or en-US.");
    }
}