using FluentValidation;

namespace Janus.Application.Contracts.Obligations.Reminders;

public sealed class PutObligationReminderScheduleCommandValidator : AbstractValidator<PutObligationReminderScheduleCommand>
{
    public PutObligationReminderScheduleCommandValidator()
    {
        RuleFor(x => x.LedgerId).NotEmpty();
        RuleFor(x => x.ObligationId).NotEmpty();
        RuleFor(x => x.IdempotencyId).NotEmpty();
        RuleFor(x => x.Stages).NotEmpty().Must(s => s.Count <= 12);
        RuleForEach(x => x.Stages).ChildRules(stage =>
        {
            stage.RuleFor(s => s.DaysBeforeDue).GreaterThanOrEqualTo(0).LessThanOrEqualTo(365);
            stage.RuleFor(s => s.Channel).IsInEnum();
        });
    }
}