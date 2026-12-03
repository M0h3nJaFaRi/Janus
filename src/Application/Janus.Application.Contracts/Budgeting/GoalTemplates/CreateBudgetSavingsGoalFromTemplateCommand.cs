using Common.Application.Cqrs.Abstractions.Commands;
using Janus.Application.Contracts.Budgeting;

namespace Janus.Application.Contracts.Budgeting.GoalTemplates;

public sealed record CreateBudgetSavingsGoalFromTemplateCommand(
    Guid LedgerId,
    Guid TemplateId,
    string? NameOverride,
    decimal? TargetAmountOverride,
    DateOnly? TargetDate,
    Guid IdempotencyId) : IIdempotentCommand<BudgetSavingsGoalDto>;