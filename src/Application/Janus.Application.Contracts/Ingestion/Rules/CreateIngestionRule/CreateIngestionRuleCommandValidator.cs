using FluentValidation;

namespace Janus.Application.Contracts.Ingestion.Rules.CreateIngestionRule;

public sealed class CreateIngestionRuleCommandValidator : AbstractValidator<CreateIngestionRuleCommand>
{
    public CreateIngestionRuleCommandValidator()
    {
        RuleFor(x => x.LedgerId).NotEmpty();
        RuleFor(x => x.IdempotencyId).NotEmpty();
        RuleFor(x => x.Name).NotEmpty().MaximumLength(128);
        RuleFor(x => x.DefinitionJson).NotEmpty().MaximumLength(16_384);
    }
}