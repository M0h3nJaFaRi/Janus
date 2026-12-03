using Common.Application.Cqrs.Abstractions.Commands;
using Janus.Application.Contracts.Budgeting;

namespace Janus.Application.Contracts.Budgeting.RoundUp;

public sealed record UpdateBudgetRoundUpRuleCommand(
    Guid LedgerId,
    bool IsEnabled,
    decimal RoundUpIncrement,
    Guid? DestinationGoalId,
    Guid IdempotencyId) : IIdempotentCommand<BudgetRoundUpRuleDto>;