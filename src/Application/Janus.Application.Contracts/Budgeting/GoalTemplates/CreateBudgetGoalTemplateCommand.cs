using Common.Application.Cqrs.Abstractions.Commands;
using Janus.Application.Contracts.Budgeting;

namespace Janus.Application.Contracts.Budgeting.GoalTemplates;

public sealed record CreateBudgetGoalTemplateCommand(
    Guid LedgerId,
    string Name,
    BudgetSavingsGoalKindApi Kind,
    decimal DefaultTargetAmount,
    int DefaultPriority,
    int SortOrder,
    Guid IdempotencyId) : IIdempotentCommand<BudgetGoalTemplateDto>;