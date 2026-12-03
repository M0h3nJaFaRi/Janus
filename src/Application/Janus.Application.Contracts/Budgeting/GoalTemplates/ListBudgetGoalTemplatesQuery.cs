using Common.Application.Cqrs.Abstractions.Queries;
using Janus.Application.Contracts.Budgeting;

namespace Janus.Application.Contracts.Budgeting.GoalTemplates;

public sealed record ListBudgetGoalTemplatesQuery(Guid LedgerId) : IQuery<IReadOnlyList<BudgetGoalTemplateDto>>;