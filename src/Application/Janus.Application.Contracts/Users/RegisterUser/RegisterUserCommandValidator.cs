using FluentValidation;

namespace Janus.Application.Contracts.Users.RegisterUser;

public sealed class RegisterUserCommandValidator : AbstractValidator<RegisterUserCommand>
{
    private static readonly string[] AllowedLocales = ["fa-IR", "en-US"];

    public RegisterUserCommandValidator()
    {
        RuleFor(x => x.IdempotencyId).NotEmpty();

        RuleFor(x => x.DisplayName)
            .NotEmpty()
            .MaximumLength(500);

        RuleFor(x => x.PreferredLocale)
            .Must(v => AllowedLocales.Contains(v, StringComparer.Ordinal))
            .WithMessage("Preferred locale must be fa-IR or en-US.");

        RuleFor(x => x.Email)
            .EmailAddress()
            .MaximumLength(320)
            .When(x => !string.IsNullOrWhiteSpace(x.Email));

        RuleFor(x => x.Phone)
            .MaximumLength(20)
            .When(x => !string.IsNullOrWhiteSpace(x.Phone));

        RuleFor(x => x)
            .Must(x => !string.IsNullOrWhiteSpace(x.Email) || !string.IsNullOrWhiteSpace(x.Phone))
            .WithMessage("Either email or phone is required.");
    }
}